using UnityEngine;

public class DetectionCorner : MonoBehaviour
{
    // Balle dans un corner
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Balle"))
            return;

        GestionnaireAudio.PlayEmpoche();
        GestionnaireJeu.Instance.OnEmpoche(other.GetComponent<PhysiqueBalle>());
        other.gameObject.SetActive(false);
    }
}
