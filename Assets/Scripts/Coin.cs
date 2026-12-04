// Coin.cs  —  mettilo in Assets/Scripts (NON nella cartella Editor)
// Moneta raccoglibile: gira, galleggia su e giu', e quando il personaggio la tocca
// fa un piccolo "pop" e sparisce. Lo script SolarpunkLevelBuilder la aggiunge da solo
// a tutte le monete del livello (con un collider trigger).

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    // tutte le monete della scena (anche quelle gia' raccolte) e quante ne hai preso
    public static readonly List<Coin> All = new List<Coin>();
    public static int Collected { get; private set; }
    public static event System.Action<Coin> OnCollected;

    // l'oggetto d'inventario "Coin" (Assets/Resources/Coin.asset): le monete prese restano
    // nell'inventario, passano al livello dopo e si possono spendere (es. dalla volpe)
    static ItemData _item;
    public static ItemData Item => _item != null ? _item : (_item = Resources.Load<ItemData>("Coin"));

    [Header("Animazione")]
    public float spinSpeed = 120f;      // gradi al secondo
    public float bobHeight = 0.08f;     // quanto sale e scende
    public float bobSpeed = 2f;

    [Header("Raccolta")]
    [Tooltip("Suono quando la prendi (facoltativo)")]
    public AudioClip pickupSound;
    [Range(0f, 1f)] public float volume = 0.8f;

    Vector3 startPos;
    float phase;
    bool taken;

    // con "Enter Play Mode Options" senza domain reload, azzera i contatori a ogni Play
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        All.Clear();
        Collected = 0;
        OnCollected = null;
        // ogni livello riparte da 0 monete raccolte (il contatore e' statico e sopravvive al cambio scena)
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        if (mode == UnityEngine.SceneManagement.LoadSceneMode.Single) Collected = 0;
    }

    void Awake()
    {
        if (!All.Contains(this)) All.Add(this);
        EnsureTrigger();
        startPos = transform.localPosition;
        phase = Random.value * Mathf.PI * 2f;
    }

    void OnDestroy() => All.Remove(this);

    // Se la moneta non ha un collider, ne crea uno "trigger" grande quanto il modello
    // (un po' piu' largo, cosi' e' facile prenderla).
    void EnsureTrigger()
    {
        var col = GetComponent<Collider>();
        if (col != null) { col.isTrigger = true; return; }
        var sphere = gameObject.AddComponent<SphereCollider>();
        sphere.isTrigger = true;
        var rends = GetComponentsInChildren<Renderer>();
        if (rends.Length == 0) { sphere.radius = 0.4f; return; }
        Bounds b = rends[0].bounds;
        foreach (var r in rends) b.Encapsulate(r.bounds);
        sphere.center = transform.InverseTransformPoint(b.center);
        float scale = Mathf.Max(transform.lossyScale.x, 0.0001f);
        sphere.radius = Mathf.Max(b.extents.x, b.extents.y, b.extents.z) / scale * 1.3f;
    }

    void Update()
    {
        if (taken) return;
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
        transform.localPosition = startPos + Vector3.up * (Mathf.Sin(Time.time * bobSpeed + phase) * bobHeight);
    }

    void OnTriggerEnter(Collider other)
    {
        if (taken) return;
        if (other.GetComponentInParent<CharacterController>() == null) return;   // solo il personaggio

        taken = true;
        Collected++;
        if (Item != null && InventoryManager.HasInstance) InventoryManager.Instance.AddItem(Item, 1, notify: false);
        if (pickupSound != null) AudioSource.PlayClipAtPoint(pickupSound, transform.position, volume);
        OnCollected?.Invoke(this);
        StartCoroutine(Pop());
    }

    IEnumerator Pop()
    {
        Vector3 s0 = transform.localScale, p0 = transform.position;
        const float duration = 0.3f;
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            float k = t / duration;
            float scale = k < 0.35f ? Mathf.Lerp(1f, 1.4f, k / 0.35f) : Mathf.Lerp(1.4f, 0f, (k - 0.35f) / 0.65f);
            transform.localScale = s0 * scale;
            transform.position = p0 + Vector3.up * (k * 0.8f);
            transform.Rotate(0f, spinSpeed * 4f * Time.deltaTime, 0f, Space.World);
            yield return null;
        }
        gameObject.SetActive(false);
    }
}