using System;
using UnityEngine;

public class GestionnaireJeu : MonoBehaviour
{
    public static GestionnaireJeu Instance { get; private set; }

    [SerializeField] private float seuilArret = 0.01f;

    public Regles Regles { get; } = new Regles();
    public bool PeutTirer { get; private set; }
    public event Action<ResultatTir> FinTir;

    private PhysiqueBalle blanche;
    private PhysiqueBalle huit;

    private Tir tir;
    private float timerTir;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        PhysiqueBalle.Melanger();
        blanche = PhysiqueBalle.Get(TypeBalle.Blanche);
        huit = PhysiqueBalle.Get(TypeBalle.Huit);
        LockCurseur(true);
    }

    private void Update()
    {
        if (Regles.PartieTerminee)
        {
            PeutTirer = false;
            return;
        }

        bool toutStop = PhysiqueBalle.ToutStop(seuilArret);

        // Replacer la blanche quand tout est arrete
        if (toutStop && !blanche.gameObject.activeSelf)
            blanche.Respawn();

        if (tir != null)
        {
            timerTir += Time.deltaTime;
            if (toutStop && timerTir > 0.5f)
                TerminerTir();
        }

        PeutTirer = tir == null && toutStop && !Regles.PartieTerminee;
    }

    public void DebutTir()
    {
        tir = new Tir();
        timerTir = 0f;
    }

    public void OnContactBlanche()
    {
        if (tir != null)
            tir.BalleTouchee = true;
    }

    public void OnEmpoche(PhysiqueBalle balle)
    {
        if (tir == null)
            return;

        if (balle.Type == TypeBalle.Blanche)
            tir.BlancheEmpochee = true;
        else
            tir.Empochees.Add(balle.Type);
    }

    private void TerminerTir()
    {
        ResultatTir resultat = Regles.Evaluer(tir);
        tir = null;

        if (resultat.ReplacerHuit)
            huit.Respawn();

        if (Regles.PartieTerminee)
        {
            LockCurseur(false);
            GestionnaireAudio.PlayVictoire();
        }
        else
        {
            GestionnaireAudio.PlayTourJoueur();
        }

        // Notif l'interface
        FinTir?.Invoke(resultat);
    }

    private static void LockCurseur(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
