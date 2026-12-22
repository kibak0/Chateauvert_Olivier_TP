using UnityEngine;

public class CameraMenu : MonoBehaviour
{
    [SerializeField] private float amplitude = 0.03f;
    [SerializeField] private float vitesse = 0.25f;

    private Vector3 depart;

    private void Start()
    {
        depart = transform.position;
    }

    private void LateUpdate()
    {
        float t = Time.time * vitesse;
        Vector3 decalage = transform.right * Mathf.Sin(t) + transform.up * (Mathf.Sin(t * 0.7f) * 0.5f);
        transform.position = depart + decalage * amplitude;
    }
}
