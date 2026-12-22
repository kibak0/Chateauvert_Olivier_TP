using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InterfaceJeu : MonoBehaviour
{
    public static InterfaceJeu Instance { get; private set; }

    [Header("Textes")]
    [SerializeField] private Text[] joueurs = new Text[2];
    [SerializeField] private Text message;

    [Header("Fin de partie")]
    [SerializeField] private GameObject ecranFin;
    [SerializeField] private Text titreFin;
    [SerializeField] private Text raisonFin;

    [Header("Style")]
    [SerializeField] private float dureeMessage = 2.5f;
    [SerializeField, Range(0f, 1f)] private float opaciteInactif = 0.35f;

    private const float DureeFade = 0.5f;

    private Regles regles;
    private float timerMessage;

    private void Start()
    {
        Instance = this;
        regles = GestionnaireJeu.Instance.Regles;
        ecranFin.SetActive(false);
        UpdateJoueurs();
        AfficherMessage($"{NomJoueur(regles.JoueurActif)} casse");
    }

    private void Update()
    {
        // Fade du message
        if (timerMessage > 0f)
        {
            timerMessage -= Time.deltaTime;
            SetAlpha(message, Mathf.Clamp01(timerMessage / DureeFade));
        }
    }

    public void AfficherResultat(ResultatTir resultat)
    {
        UpdateJoueurs();

        if (regles.PartieTerminee)
            AfficherFin(resultat.RaisonFin);
        else if (resultat.Faute == Faute.BlancheEmpochee)
            AfficherMessage("Faute · blanche empochée");
        else if (resultat.Faute == Faute.AucuneBalleTouchee)
            AfficherMessage("Faute · aucune balle touchée");
        else if (resultat.GroupesAssignes)
            AfficherMessage($"{NomJoueur(regles.JoueurActif)} · {NomGroupe(regles.GroupeDe(regles.JoueurActif))}");
    }

    // Joueur actif en blanc
    private void UpdateJoueurs()
    {
        for (int i = 0; i < 2; i++)
        {
            bool actif = !regles.PartieTerminee && regles.JoueurActif == i;
            joueurs[i].text = $"{NomJoueur(i)}\n{TexteGroupe(i)}";
            SetAlpha(joueurs[i], actif ? 1f : opaciteInactif);
        }
    }

    private string TexteGroupe(int joueur)
    {
        Groupe groupe = regles.GroupeDe(joueur);
        if (groupe == Groupe.Aucun)
            return "";

        if (regles.SurLaHuit(joueur))
            return $"{NomGroupe(groupe)} · la 8";

        return $"{NomGroupe(groupe)} · {regles.Restantes(groupe)}";
    }

    private void AfficherMessage(string texte)
    {
        message.text = texte;
        timerMessage = dureeMessage + DureeFade;
        SetAlpha(message, 1f);
    }

    private void AfficherFin(string raison)
    {
        timerMessage = 0f;
        SetAlpha(message, 0f);

        titreFin.text = $"{NomJoueur(regles.Gagnant)} gagne";
        raisonFin.text = raison;
        ecranFin.SetActive(true);
    }

    // Bouton Rejouer
    public void Rejouer()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Bouton Menu
    public void Menu()
    {
        SceneManager.LoadScene("MainMenuScene");
    }

    private static void SetAlpha(Text texte, float alpha)
    {
        Color couleur = texte.color;
        couleur.a = alpha;
        texte.color = couleur;
    }

    private static string NomJoueur(int joueur) => $"Joueur {joueur + 1}";

    private static string NomGroupe(Groupe groupe) => groupe == Groupe.Pleines ? "Pleines" : "Rayées";
}
