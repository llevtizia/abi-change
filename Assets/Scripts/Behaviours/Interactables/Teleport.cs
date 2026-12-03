using MoreMountains.Tools;
using UnityEngine;

public class Teleport : Interactable
{
    [SerializeField] Teleport destination;
    [SerializeField] Vector3 offset;
    [SerializeField] AudioClip teleport;

    public override void Interact()
    {
        base.Interact();
        Debug.Log("Teleporting");
        destination.TeleportPlayer();
        RemoveInteractableFromList(this);
        MMSoundManagerSoundPlayEvent.Trigger(teleport, MMSoundManagerPlayOptions.Default);
    }

    public void TeleportPlayer()
    {
        PlayerController.Instance.SetPosition(transform.position + offset);
    }

#if UNITY_EDITOR

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(transform.position + offset, .2f);
    }

#endif

}
