using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

[AddComponentMenu("Hero Blocks/Abilities/Interactable")]
[RequireComponent(typeof(Collider))]
public class Interactable : MonoBehaviour
{
    [SerializeField] Canvas interactCanvas;

    [field: SerializeField]
    public UnityEvent OnInteract { get; private set; }

    public bool CanInteract => _interactables.LastOrDefault() == this;

    // vero se il personaggio e' vicino a qualcosa con cui interagire (es. il tasto E sopra un NPC)
    public static bool AnyAvailable => _interactables.Count > 0;

    static List<Interactable> _interactables = new List<Interactable>();
    static UnityEvent InteractablesChanged = new UnityEvent();

    static protected void AddInteractableToList(Interactable interactable)
    {
        _interactables.Add(interactable);
        InteractablesChanged.Invoke();
    }

    static protected void RemoveInteractableFromList(Interactable interactable)
    {
        if (!_interactables.Contains(interactable)) return;

        _interactables.Remove(interactable);
        InteractablesChanged.Invoke();
    }

    protected virtual void Start()
    {
        if (interactCanvas != null)
        {
            interactCanvas.gameObject.SetActive(false);
        }
    }

    public static void HandleInteraction()
    {
        if (_interactables.Count == 0) return;

        var interactable = _interactables.Last();

        interactable.Interact();
        interactable.OnInteract.Invoke();
    }

    public virtual void Interact()
    {
    }

    void UpdateInteractable()
    {
        if (interactCanvas == null) return;
        if (interactCanvas.gameObject.activeSelf == CanInteract) return;

        interactCanvas.gameObject.SetActive(CanInteract);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!enabled) return;
        if (!other.CompareTag("Player")) return;

        AddInteractableToList(this);

    }

    void OnTriggerExit(Collider other)
    {
        if (!enabled) return;
        if (!other.CompareTag("Player")) return;

        RemoveInteractableFromList(this);
    }

    protected virtual void OnEnable()
    {
        InteractablesChanged.AddListener(UpdateInteractable);
    }

    protected virtual void OnDisable()
    {
        RemoveInteractableFromList(this);
    }
}
