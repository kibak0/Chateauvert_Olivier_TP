using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    [SerializeField] private string sceneJeu = "InGameScene";
    [SerializeField] private GameObject boutons;
    [SerializeField] private GameObject panneauInfo;
    [SerializeField] private string lienGithub = "https://github.com/kibak0";

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Bouton Jouer
    public void Jouer()
    {
        SceneManager.LoadScene(sceneJeu);
    }

    // Boutons Info / retour
    public void ToggleInfo()
    {
        panneauInfo.SetActive(!panneauInfo.activeSelf);
        boutons.SetActive(!panneauInfo.activeSelf);
    }

    // Logo
    public void OuvrirGithub()
    {
        Application.OpenURL(lienGithub);
    }
}
