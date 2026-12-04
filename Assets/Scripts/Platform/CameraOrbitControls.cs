// CameraOrbitControls.cs — sta sulla PlatformCamera (Assets/Prefabs/_/Platform/PlatformCamera.prefab)
// Q / E    : gira la camera intorno al personaggio, a scatti (45 gradi), con un movimento morbido.
//            Se c'e' qualcuno con cui parlare (compare il tasto "E"), E serve per parlare e non gira.
// R / F    : alza / abbassa la camera (guarda piu' dall'alto / piu' di lato), a scatti, entro un limite.
// Rotellina: avvicina / allontana la camera, entro un limite.
// L'inquadratura di partenza resta quella di prima: stessa altezza, distanza e inclinazione.
// Il personaggio si muove rispetto alla camera (PlayerPlatform): "avanti" e' sempre verso l'alto dello schermo.
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CinemachineOrbitalFollow))]
public class CameraOrbitControls : MonoBehaviour
{
    [Header("Rotazione (Q / E)")]
    [Tooltip("Gradi per ogni pressione di Q o E")]
    public float rotateStep = 45f;
    [Tooltip("Quanto in fretta la camera raggiunge la nuova direzione")]
    public float rotateSmoothing = 8f;

    [Header("Inclinazione (R / F)")]
    [Tooltip("Gradi per ogni pressione di R o F")]
    public float pitchStep = 10f;
    [Tooltip("Inclinazione minima (camera bassa, guarda di lato)")]
    public float minPitch = 10f;
    [Tooltip("Inclinazione massima (camera alta, guarda dall'alto)")]
    public float maxPitch = 80f;

    [Header("Zoom (rotellina)")]
    [Tooltip("1 = distanza di partenza. Piu' basso = piu' vicino")]
    public float minZoom = 0.55f;
    public float maxZoom = 1.5f;
    [Tooltip("Quanto cambia lo zoom per ogni scatto della rotellina")]
    public float zoomStep = 0.1f;
    public float zoomSmoothing = 8f;

    CinemachineOrbitalFollow _follow;
    float _distance;          // distanza tra la camera e il punto che guarda (all'inizio)
    float _lookAhead;         // quanto davanti al personaggio sta il punto che la camera guarda
    float _lookHeight;        // altezza di quel punto rispetto al personaggio
    float _targetPitch, _pitch;
    float _targetYaw, _yaw;
    float _targetZoom = 1f, _zoom = 1f;

    void Awake()
    {
        _follow = GetComponent<CinemachineOrbitalFollow>();
        _targetYaw = _yaw = transform.eulerAngles.y;
        _targetPitch = _pitch = transform.eulerAngles.x;
        // dalla posizione e inclinazione di partenza ricava il punto guardato (all'altezza del personaggio)
        // e la distanza: cambiando inclinazione la camera gira intorno a quel punto
        var offset = Quaternion.Euler(0f, -_yaw, 0f) * _follow.TargetOffset;
        float sin = Mathf.Sin(_pitch * Mathf.Deg2Rad), cos = Mathf.Cos(_pitch * Mathf.Deg2Rad);
        _distance = sin > 0.01f ? offset.y / sin : offset.magnitude;
        _lookAhead = offset.z + _distance * cos;
        _lookHeight = offset.y - _distance * sin;
    }

    void Update()
    {
        if (CanControl()) ReadInput();

        float k = 1f - Mathf.Exp(-rotateSmoothing * Time.unscaledDeltaTime);
        _yaw = Mathf.LerpAngle(_yaw, _targetYaw, k);
        _pitch = Mathf.Lerp(_pitch, _targetPitch, k);
        _zoom = Mathf.Lerp(_zoom, _targetZoom, 1f - Mathf.Exp(-zoomSmoothing * Time.unscaledDeltaTime));

        var rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        var lookPoint = Quaternion.Euler(0f, _yaw, 0f) * new Vector3(0f, _lookHeight, _lookAhead);
        _follow.TargetOffset = (lookPoint - rotation * Vector3.forward * _distance) * _zoom;
        transform.rotation = rotation;
    }

    // niente comandi con il gioco in pausa, nelle schermate (start/vittoria/oggetto) e durante i dialoghi
    static bool CanControl() => !PauseUtility.IsPaused() && Time.timeScale > 0f;

    void ReadInput()
    {
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.qKey.wasPressedThisFrame) _targetYaw -= rotateStep;
            if (kb.eKey.wasPressedThisFrame && !Interactable.AnyAvailable) _targetYaw += rotateStep;
            if (kb.rKey.wasPressedThisFrame) _targetPitch = Mathf.Clamp(_targetPitch + pitchStep, minPitch, maxPitch);
            if (kb.fKey.wasPressedThisFrame) _targetPitch = Mathf.Clamp(_targetPitch - pitchStep, minPitch, maxPitch);
        }

        var mouse = Mouse.current;
        if (mouse != null)
        {
            float scroll = mouse.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0.01f)
                _targetZoom = Mathf.Clamp(_targetZoom - Mathf.Sign(scroll) * zoomStep, minZoom, maxZoom);
        }
    }
}
