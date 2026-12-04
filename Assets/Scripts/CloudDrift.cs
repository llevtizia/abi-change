// CloudDrift.cs — fa galleggiare piano una nuvola avanti e indietro (e un po' su e giu').
// Lo script SolarpunkLevelBuilder lo mette da solo sulle nuvole.
using UnityEngine;

public class CloudDrift : MonoBehaviour
{
    [Tooltip("Di quanti metri si sposta avanti e indietro")]
    public float distance = 1.5f;
    [Tooltip("Secondi per andare e tornare")]
    public float period = 40f;
    public float bobHeight = 0.15f;

    Vector3 start;
    float phase;

    void Start()
    {
        start = transform.localPosition;
        phase = (start.x * 0.37f + start.z * 0.61f) % (Mathf.PI * 2f);   // ogni nuvola parte in un punto diverso
    }

    void Update()
    {
        float t = Time.time * Mathf.PI * 2f / Mathf.Max(1f, period) + phase;
        transform.localPosition = start + new Vector3(Mathf.Sin(t) * distance, Mathf.Sin(t * 1.7f) * bobHeight, 0f);
    }
}
