using UnityEngine;
using UnityEngine.InputSystem;

public class Joueur : MonoBehaviour
{
    [Header("Visée")]
    [SerializeField] private float vitesseRotation = 120f;
    [SerializeField] private Vector3 decalageRotationQueue = Vector3.zero;
    [SerializeField] private float decalagePositionQueue = 0.85f;

    [Header("Puissance du tir")]
    [SerializeField] private float vitesseChargement = 8f;
    [SerializeField] private float forceMaximale = 10f;

    [Header("Commandes")]
    [SerializeField] private InputActionReference actionRotation;
    [SerializeField] private InputActionReference actionTir;

    [Header("References")]
    [SerializeField] private GameObject balleBlanche;
    [SerializeField] private GameObject pivotQueue;
    [SerializeField] private GameObject meshQueue;

    private const float ReculQueue = 0.015f;
    private const float VolumeTirMin = 0.2f;

    private Rigidbody rbBalle;
    private float angleInitial;
    private float angleVisee;
    private float forceTir;
    private bool enChargement;

    private Vector3 DirectionTir => Quaternion.AngleAxis(angleInitial + angleVisee, Vector3.up) * Vector3.right;

    private void Awake()
    {
        angleInitial = transform.eulerAngles.y;
        rbBalle = balleBlanche.GetComponent<Rigidbody>();
        pivotQueue.SetActive(false);
    }

    private void OnEnable()
    {
        actionRotation.action.Enable();
        actionTir.action.Enable();
    }

    private void OnDisable()
    {
        actionRotation.action.Disable();
        actionTir.action.Disable();
    }

    private void Update()
    {
        // Queue visible seulement quand on peut tirer
        bool peutTirer = GestionnaireJeu.Instance.PeutTirer;
        if (peutTirer != pivotQueue.activeSelf)
            ShowQueue(peutTirer);

        if (!peutTirer)
            return;

        Viser();
        Charger();
        PlacerQueue();
    }

    private void ShowQueue(bool visible)
    {
        pivotQueue.SetActive(visible);
        enChargement = false;
        forceTir = 0f;
    }

    private void Viser()
    {
        float rotation = actionRotation.action.ReadValue<float>();
        angleVisee = Mathf.Repeat(angleVisee + rotation * vitesseRotation * Time.deltaTime, 360f);
    }

    // Garder appuye pour charge / relacher pour tir
    private void Charger()
    {
        InputAction tir = actionTir.action;

        if (tir.WasPressedThisFrame())
        {
            enChargement = true;
            forceTir = 0f;
        }

        if (!enChargement)
            return;

        if (tir.IsPressed())
            forceTir = Mathf.Min(forceTir + vitesseChargement * Time.deltaTime, forceMaximale);

        if (tir.WasReleasedThisFrame())
            Tirer();
    }

    private void Tirer()
    {
        GestionnaireJeu.Instance.DebutTir();
        rbBalle.AddForce(DirectionTir * forceTir, ForceMode.Impulse);
        GestionnaireAudio.PlayTir(Mathf.Lerp(VolumeTirMin, 1f, forceTir / forceMaximale));

        enChargement = false;
        forceTir = 0f;
    }

    private void PlacerQueue()
    {
        Quaternion rotation = Quaternion.LookRotation(DirectionTir, Vector3.up) * Quaternion.Euler(decalageRotationQueue);
        pivotQueue.transform.SetPositionAndRotation(balleBlanche.transform.position, rotation);
        meshQueue.transform.localPosition = new Vector3(0f, 0f, decalagePositionQueue + forceTir * ReculQueue);
    }
}
