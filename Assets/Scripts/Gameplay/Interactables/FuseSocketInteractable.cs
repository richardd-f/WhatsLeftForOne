using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public sealed class FuseSocketInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private FuseBoxInteractable fuseBox;
        [SerializeField] private int bayIndex;

        private InventoryItemId _cachedHeld = InventoryItemId.None;

        public void Configure(FuseBoxInteractable owner, int index)
        {
            fuseBox = owner;
            bayIndex = index;
        }

        public bool CanInteract(PlayerInteractor interactor)
        {
            _cachedHeld = interactor.Inventory != null ? interactor.Inventory.SelectedItem : InventoryItemId.None;
            return fuseBox != null && fuseBox.IsDoorOpen && !fuseBox.IsSolved;
        }

        public string PromptText
        {
            get
            {
                string label = FuseBoxInteractable.BayLabel(bayIndex);
                if (fuseBox != null)
                {
                    InventoryItemId installed = fuseBox.GetInstalled(bayIndex);
                    if (installed != InventoryItemId.None)
                    {
                        return $"[E] Remove {ItemCatalog.Get(installed).DisplayName} (Bay {label})";
                    }
                }
                if (FuseBoxInteractable.IsFuse(_cachedHeld))
                {
                    return $"[E] Insert {ItemCatalog.Get(_cachedHeld).DisplayName} into Bay {label}";
                }
                return $"[E] Bay {label} — Hold a Fuse to Insert";
            }
        }

        public void Interact(PlayerInteractor interactor)
        {
            fuseBox?.InteractSocket(bayIndex, interactor);
        }
    }
}
