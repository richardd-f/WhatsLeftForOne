using BunkerEscape.Core;
using UnityEngine;

namespace BunkerEscape.Gameplay.Interactables
{
    public sealed class Zone4LadderAssembly : MonoBehaviour, IInteractable
    {
        public enum AssemblyState
        {
            OneLadderOnly = 0,
            TwoLaddersUnbound = 1,
            BoundDoubleLadder = 2,
            Taken = 3
        }

        [SerializeField] private GameObject secondLadderVisual;
        [SerializeField] private GameObject wireBindingVisual;
        [SerializeField] private GameObject fullAssemblyRoot;
        [SerializeField] private AssemblyState state = AssemblyState.OneLadderOnly;

        public AssemblyState CurrentState => state;

        public void Configure(GameObject secondVisual, GameObject wireVisual, GameObject assemblyRoot)
        {
            secondLadderVisual = secondVisual;
            wireBindingVisual = wireVisual;
            fullAssemblyRoot = assemblyRoot;
            state = AssemblyState.OneLadderOnly;
            RefreshVisuals();
        }

        private void Awake()
        {
            RefreshVisuals();
        }

        private void RefreshVisuals()
        {
            if (fullAssemblyRoot != null) fullAssemblyRoot.SetActive(state != AssemblyState.Taken);
            if (secondLadderVisual != null) secondLadderVisual.SetActive(state >= AssemblyState.TwoLaddersUnbound && state != AssemblyState.Taken);
            if (wireBindingVisual != null) wireBindingVisual.SetActive(state >= AssemblyState.BoundDoubleLadder && state != AssemblyState.Taken);
        }

        public bool CanTakeBoundLadder(PlayerInteractor interactor) =>
            state == AssemblyState.BoundDoubleLadder &&
            interactor != null &&
            interactor.Inventory != null &&
            !interactor.Inventory.HasItem(InventoryItemId.DoubleSidedLadder);

        public string PromptText => state switch
        {
            AssemblyState.OneLadderOnly => "[E] Lean Second Ladder Together",
            AssemblyState.TwoLaddersUnbound => "[E] Bind Ladders with Steel Wire",
            AssemblyState.BoundDoubleLadder => "[F] Take Double-Sided Ladder",
            _ => string.Empty
        };

        public bool CanInteract(PlayerInteractor interactor)
        {
            if (interactor == null || interactor.Inventory == null) return false;
            InventoryItemId held = interactor.Inventory.SelectedItem;
            return state switch
            {
                AssemblyState.OneLadderOnly => held == InventoryItemId.SingleLadder,
                AssemblyState.TwoLaddersUnbound => held == InventoryItemId.SteelWire,
                AssemblyState.BoundDoubleLadder => CanTakeBoundLadder(interactor),
                _ => false
            };
        }

        public void Interact(PlayerInteractor interactor)
        {
            if (!CanInteract(interactor)) return;

            if (state == AssemblyState.OneLadderOnly)
            {
                if (interactor.Inventory.RemoveItem(InventoryItemId.SingleLadder))
                {
                    state = AssemblyState.TwoLaddersUnbound;
                    if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("slam", 0.4f);
                    RefreshVisuals();
                }
            }
            else if (state == AssemblyState.TwoLaddersUnbound)
            {
                if (interactor.Inventory.RemoveItem(InventoryItemId.SteelWire))
                {
                    state = AssemblyState.BoundDoubleLadder;
                    if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("slam", 0.45f);
                    RefreshVisuals();
                }
            }
            else if (state == AssemblyState.BoundDoubleLadder)
            {
                TakeBoundLadder(interactor);
            }
        }

        public void TakeBoundLadder(PlayerInteractor interactor)
        {
            if (!CanTakeBoundLadder(interactor)) return;
            if (interactor.Inventory.AddItem(InventoryItemId.DoubleSidedLadder))
            {
                state = AssemblyState.Taken;
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("slam", 0.4f);
                interactor.Hud?.SetInteractPrompt(string.Empty, false);
                RefreshVisuals();
            }
        }
    }
}
