using UnityEngine;

// Oggetto passivo: finche' e' nell'inventario il personaggio cammina piu' veloce.
// Non va equipaggiato e non serve nessun tasto. I passi si consumano in base alla
// distanza percorsa, quindi andare piu' veloci non costa passi in piu'.
[CreateAssetMenu(fileName = "Speed Boost", menuName = "Hero Blocks/Items/Speed Boost")]
public class SpeedBoostItem : ItemData
{
    [SerializeField, Min(1f)] float speedMultiplier = 1.3f;

    public override void OnPickup(InventoryItem inventoryItem)
    {
        var player = PlayerController.TryGetInstance();
        if (player != null && player.Controller != null) player.Controller.SpeedMultiplier = speedMultiplier;
    }

    public override void OnDrop(InventoryItem inventoryItem)
    {
        var player = PlayerController.TryGetInstance();
        if (player != null && player.Controller != null) player.Controller.SpeedMultiplier = 1f;
    }
}
