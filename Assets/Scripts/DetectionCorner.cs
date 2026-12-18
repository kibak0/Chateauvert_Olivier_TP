using UnityEngine;

public class DetectionCorner : MonoBehaviour
{
    // Balle dans un corner
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Balle"))
            return;

        GestionnaireAudio.PlayEmpoche();

        if (other.TryGetComponent(out PhysiqueBalle balle))
            GestionnaireJeu.Instance.OnEmpoche(balle);

        other.gameObject.SetActive(false);
    }
}
