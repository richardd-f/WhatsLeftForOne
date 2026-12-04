using BunkerEscape.Core;
using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public sealed class PickupItemInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private InventoryItemId itemId;
        [SerializeField] private string pickupVerb = "Pick up";

        public void Configure(InventoryItemId id, string verb = "Pick up")
        {
            itemId = id;
            pickupVerb = verb;
        }

        public string PromptText => $"[E] {pickupVerb} {ItemCatalog.Get(itemId).DisplayName}";

        public bool CanInteract(PlayerInteractor interactor) => gameObject.activeSelf && itemId != InventoryItemId.None;

        public void Interact(PlayerInteractor interactor)
        {
            if (interactor.Inventory != null && interactor.Inventory.AddItem(itemId))
            {
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("slam", 0.35f);
                if (interactor.Hud != null)
                {
                    interactor.Hud.ShowSubtitle($"Collected: {ItemCatalog.Get(itemId).DisplayName}.", 2.8f);
                }
                gameObject.SetActive(false);
            }
        }
    }
}
