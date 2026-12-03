// FogZone.cs  —  mettilo in Assets/Scripts (NON nella cartella Editor)
// Quando il personaggio entra nel box, la nebbia sfuma fino a sparire.
// Quando esce, torna com'era.
//
// Uso: GameObject > Create Empty, chiamalo "FogZone", Add Component > Fog Zone.
// Il BoxCollider viene aggiunto da solo: ridimensionalo con "Edit Collider"
// o cambiando Size/Center nell'Inspector per coprire la zona che vuoi.

using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class FogZone : MonoBehaviour
{
    [Tooltip("Densita' della nebbia dentro la zona (0 = niente nebbia)")]
    public float densityInside = 0f;

    [Tooltip("Secondi per passare da una densita' all'altra")]
    public float fadeTime = 1.5f;

    static float outsideDensity = -1f;   // densita' originale della scena
    static int playersInside;            // conta le zone attive (se ce n'e' piu' di una)
    static float targetDensity;
    static FogZone driver;               // una sola zona si occupa della sfumatura

    void Reset()
    {
        var box = GetComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(10f, 6f, 10f);
    }

    void Awake()
    {
        GetComponent<BoxCollider>().isTrigger = true;
        if (outsideDensity < 0f) outsideDensity = RenderSettings.fogDensity;
        targetDensity = RenderSettings.fogDensity;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer(other)) return;
        playersInside++;
        targetDensity = densityInside;
        driver = this;
    }

    void OnTriggerExit(Collider other)
    {
        if (!IsPlayer(other)) return;
        playersInside = Mathf.Max(0, playersInside - 1);
        if (playersInside == 0) targetDensity = outsideDensity;
        driver = this;
    }

    void Update()
    {
        if (driver != this) return;
        float speed = Mathf.Max(outsideDensity, 0.001f) / Mathf.Max(fadeTime, 0.01f);
        RenderSettings.fogDensity = Mathf.MoveTowards(RenderSettings.fogDensity, targetDensity, speed * Time.deltaTime);
    }

    void OnDestroy()
    {
        // all'uscita dal Play rimette la nebbia originale
        if (outsideDensity >= 0f) RenderSettings.fogDensity = outsideDensity;
        playersInside = 0;
        outsideDensity = -1f;
        driver = null;
    }

    // Il tuo personaggio ha un CharacterController: lo usiamo per riconoscerlo
    static bool IsPlayer(Collider c) => c.GetComponentInParent<CharacterController>() != null;

    void OnDrawGizmos()
    {
        var box = GetComponent<BoxCollider>();
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(0.6f, 0.85f, 1f, 0.15f);
        Gizmos.DrawCube(box.center, box.size);
        Gizmos.color = new Color(0.6f, 0.85f, 1f, 0.8f);
        Gizmos.DrawWireCube(box.center, box.size);
    }
}