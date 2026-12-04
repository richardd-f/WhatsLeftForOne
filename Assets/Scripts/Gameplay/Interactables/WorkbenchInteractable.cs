using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public sealed class WorkbenchInteractable : MonoBehaviour, IInteractable
    {
        public string PromptText => "[E] Open Inventory (Select Two Parts to Combine)";

        public bool CanInteract(PlayerInteractor interactor) => interactor.InventoryUI != null;

        public void Interact(PlayerInteractor interactor)
        {
            interactor.InventoryUI?.Open(true);
        }
    }
}
