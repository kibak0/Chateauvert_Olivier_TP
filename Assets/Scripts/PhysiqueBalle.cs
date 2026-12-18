using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PhysiqueBalle : MonoBehaviour
{
    [Header("Friction")]
    [SerializeField] private float linearDecel = 0.4f;
    [SerializeField] private float angularDecel = 4f;
    [SerializeField] private float stopSpeed = 0.03f;
    [SerializeField] private float stopAngular = 0.3f;

    [Header("Son des chocs")]
    [SerializeField] private float vitesseChocMin = 0.05f;
    [SerializeField] private float vitesseChocMax = 3f;

    private const float VolumeChocMin = 0.15f;
    private const float SeuilBande = 0.5f; // Horizontal = bande

    // Balles sur la table
    private static readonly List<PhysiqueBalle> balles = new List<PhysiqueBalle>();

    public TypeBalle Type { get; private set; }

    private Rigidbody rb;
    private Vector3 positionDepart;
    private float rayon;

    // Detection des bandes
    private Vector3 vitesseAvant;
    private bool bandeAvant;
    private bool bandeMaintenant;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        Type = TypeDuNumero(NumeroDuNom(name));
        positionDepart = transform.position;

        rayon = GetComponent<SphereCollider>().radius * transform.lossyScale.x;
    }

    private void OnEnable() => balles.Add(this);
    private void OnDisable() => balles.Remove(this);

    public static PhysiqueBalle Get(TypeBalle type) => balles.Find(balle => balle.Type == type);

    public static bool ToutStop(float seuil)
    {
        foreach (PhysiqueBalle balle in balles)
        {
            if (balle.rb.linearVelocity.sqrMagnitude > seuil * seuil)
                return false;
        }
        return true;
    }

    // Melanger le rack 8 reste au centre
    public static void Melanger()
    {
        List<PhysiqueBalle> rack = balles.FindAll(balle => balle.Type == TypeBalle.Pleine || balle.Type == TypeBalle.Rayee);
        for (int i = rack.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            Vector3 position = rack[i].transform.position;
            rack[i].Placer(rack[j].transform.position);
            rack[j].Placer(position);
        }
    }

    // Bouger transform et rb
    private void Placer(Vector3 position)
    {
        transform.position = position;
        rb.position = position;
    }

    // Replacer au point de depart
    public void Respawn()
    {
        Vector3 position = positionDepart;
        Vector3 ecart = Vector3.right * (rayon * 2.2f);

        for (int i = 1; i <= 3 && !EstLibre(position); i++)
        {
            position = positionDepart + ecart * i;
            if (!EstLibre(position))
                position = positionDepart - ecart * i;
        }

        transform.SetPositionAndRotation(position, Quaternion.identity);
        gameObject.SetActive(true);
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    private bool EstLibre(Vector3 position)
    {
        foreach (PhysiqueBalle balle in balles)
        {
            if (balle != this && Vector3.Distance(balle.transform.position, position) < rayon * 2f)
                return false;
        }
        return true;
    }

    private static int NumeroDuNom(string nom)
    {
        int separateur = nom.LastIndexOf('_');
        return separateur >= 0 && int.TryParse(nom.Substring(separateur + 1), out int n) ? n : 0;
    }

    private static TypeBalle TypeDuNumero(int n) =>
        n == 8 ? TypeBalle.Huit
        : n >= 1 && n <= 7 ? TypeBalle.Pleine
        : n >= 9 && n <= 15 ? TypeBalle.Rayee
        : TypeBalle.Blanche;

    private void FixedUpdate()
    {
        // Etat du pas precedent
        bandeAvant = bandeMaintenant;
        bandeMaintenant = false;

        if (rb.IsSleeping())
        {
            vitesseAvant = Vector3.zero;
            return;
        }

        Friction();
        vitesseAvant = rb.linearVelocity;
    }

    private void Friction()
    {
        Vector3 v = rb.linearVelocity;
        Vector3 w = rb.angularVelocity;

        if (v.sqrMagnitude < stopSpeed * stopSpeed && w.sqrMagnitude < stopAngular * stopAngular)
        {
            // Stop la balle
            if (v != Vector3.zero || w != Vector3.zero)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            return;
        }

        float vitesse = Mathf.Max(0f, v.magnitude - linearDecel * Time.fixedDeltaTime);
        rb.linearVelocity = v.normalized * vitesse;
        rb.angularVelocity = Vector3.MoveTowards(w, Vector3.zero, angularDecel * Time.fixedDeltaTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Pas Rigidbody = table
        if (collision.rigidbody == null)
        {
            CheckBande(collision);
            return;
        }

        if (!collision.rigidbody.TryGetComponent(out PhysiqueBalle autre))
            return;

        if (Type == TypeBalle.Blanche)
            GestionnaireJeu.Instance.OnContactBlanche();

        // Son une seule fois
        if (GetHashCode() < autre.GetHashCode())
            GestionnaireAudio.PlayChocBalle(VolumeChoc(collision.relativeVelocity.magnitude));
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.rigidbody == null)
            CheckBande(collision);
    }

    private void CheckBande(Collision collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector3 normale = collision.GetContact(i).normal;
            if (Mathf.Abs(normale.y) >= SeuilBande)
                continue; // Tapis

            bandeMaintenant = true;
            if (!bandeAvant)
            {
                bandeAvant = true;
                GestionnaireAudio.PlayChocBande(VolumeChoc(Mathf.Abs(Vector3.Dot(vitesseAvant, normale))));
            }
            return;
        }
    }

    // Volume selon la vitesse
    private float VolumeChoc(float vitesse) =>
        vitesse < vitesseChocMin ? 0f
        : Mathf.Lerp(VolumeChocMin, 1f, Mathf.InverseLerp(vitesseChocMin, vitesseChocMax, vitesse));
}
