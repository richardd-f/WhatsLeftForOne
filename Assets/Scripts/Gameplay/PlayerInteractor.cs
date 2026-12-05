using BunkerEscape.Core;
using BunkerEscape.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BunkerEscape.Gameplay
{
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private FirstPersonController controller;
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private GameplayHUDController hud;
        [SerializeField] private InventoryUIController inventoryUI;
        [SerializeField] private NoteOverlayController noteOverlay;
        [SerializeField] private PauseMenuController pauseMenu;
        [SerializeField] private DialLockUIController dialLockUI;
        [SerializeField] private HallucinationController hallucination;
        [SerializeField] private FirstPersonHeldItem heldItem;
        [SerializeField] private float interactDistance = 2.6f;

        private IInteractable _currentTarget;

        public FirstPersonController Controller => controller;
        public PlayerInventory Inventory => inventory;
        public GameplayHUDController Hud => hud;
        public NoteOverlayController NoteOverlay => noteOverlay;
        public InventoryUIController InventoryUI => inventoryUI;
        public DialLockUIController DialLockUI => dialLockUI;
        public HallucinationController Hallucination => hallucination;
        public FirstPersonHeldItem HeldItem => heldItem;
        public bool HasInteractedOnce { get; private set; }

        public void Configure(
            FirstPersonController ctrl,
            PlayerInventory inv,
            GameplayHUDController hudCtrl,
            InventoryUIController invUi,
            NoteOverlayController noteUi,
            PauseMenuController pauseUi,
            DialLockUIController dialUi,
            HallucinationController hallu,
            FirstPersonHeldItem heldRig = null)
        {
            controller = ctrl;
            inventory = inv;
            hud = hudCtrl;
            inventoryUI = invUi;
            noteOverlay = noteUi;
            pauseMenu = pauseUi;
            dialLockUI = dialUi;
            hallucination = hallu;
            heldItem = heldRig;
        }

        private void Update()
        {
            var flow = GameFlowManager.Instance;
            if (flow == null) return;

            var kb = Keyboard.current;
            if (kb == null) return;

            if (kb.escapeKey.wasPressedThisFrame)
            {
                HandleEscape(flow);
                return;
            }

            if (flow.CurrentState == GameState.NoteOverlay)
            {
                if (kb.eKey.wasPressedThisFrame && noteOverlay != null)
                {
                    noteOverlay.Close();
                }
                return;
            }

            if (flow.CurrentState == GameState.InventoryOverlay)
            {
                if ((kb.tabKey.wasPressedThisFrame || kb.iKey.wasPressedThisFrame) && inventoryUI != null)
                {
                    inventoryUI.Close();
                }
                return;
            }

            if (flow.CurrentState != GameState.Playing) return;

            if (kb.tabKey.wasPressedThisFrame || kb.iKey.wasPressedThisFrame)
            {
                if (hud != null) hud.SetInteractPrompt(string.Empty, false);
                if (inventoryUI != null) inventoryUI.Open(false);
                return;
            }

            HandleQuickItemSwitch(kb);
            UpdateRaycast();

            if (kb.fKey.wasPressedThisFrame)
            {
                if (_currentTarget is Interactables.Zone4LadderAssembly ladderAsm && ladderAsm.CanTakeBoundLadder(this))
                {
                    HasInteractedOnce = true;
                    ladderAsm.TakeBoundLadder(this);
                    return;
                }
                if (_currentTarget is LadderInteractable ladder && ladder.CanTake(this))
                {
                    HasInteractedOnce = true;
                    ladder.TakeLadder(this);
                    return;
                }
                if (inventory != null && inventory.SelectedItem == InventoryItemId.AuxBusLog && inventoryUI != null)
                {
                    if (hud != null) hud.SetInteractPrompt(string.Empty, false);
                    inventoryUI.OpenAuxBusLogFromGameplay();
                    return;
                }
                if (inventory != null && inventory.SelectedItem == InventoryItemId.UVFlashlight && heldItem != null)
                {
                    heldItem.ToggleUVLight();
                    return;
                }
            }

            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                if (inventory != null && inventory.SelectedItem == InventoryItemId.AuxBusLog && inventoryUI != null)
                {
                    if (hud != null) hud.SetInteractPrompt(string.Empty, false);
                    inventoryUI.OpenAuxBusLogFromGameplay();
                    return;
                }
                if (inventory != null && inventory.SelectedItem == InventoryItemId.UVFlashlight && heldItem != null)
                {
                    heldItem.ToggleUVLight();
                }
            }

            if (kb.eKey.wasPressedThisFrame && _currentTarget != null && _currentTarget.CanInteract(this))
            {
                HasInteractedOnce = true;
                _currentTarget.Interact(this);
            }
        }

        private void HandleQuickItemSwitch(Keyboard kb)
        {
            if (inventory == null) return;
            if (kb.digit1Key.wasPressedThisFrame) inventory.SelectSlotIndex(0);
            else if (kb.digit2Key.wasPressedThisFrame) inventory.SelectSlotIndex(1);
            else if (kb.digit3Key.wasPressedThisFrame) inventory.SelectSlotIndex(2);
            else if (kb.digit4Key.wasPressedThisFrame) inventory.SelectSlotIndex(3);
            else if (kb.digit5Key.wasPressedThisFrame) inventory.SelectSlotIndex(4);
            else if (kb.digit6Key.wasPressedThisFrame) inventory.SelectSlotIndex(5);

            var mouse = Mouse.current;
            if (mouse != null)
            {
                float scrollY = mouse.scroll.ReadValue().y;
                if (scrollY > 0.5f) inventory.CycleSelectedItem(-1);
                else if (scrollY < -0.5f) inventory.CycleSelectedItem(1);
            }
        }

        private void HandleEscape(GameFlowManager flow)
        {
            switch (flow.CurrentState)
            {
                case GameState.NoteOverlay:
                    if (noteOverlay != null) noteOverlay.Close();
                    break;
                case GameState.InventoryOverlay:
                    if (inventoryUI != null) inventoryUI.Close();
                    break;
                case GameState.DialLockOverlay:
                    if (dialLockUI != null) dialLockUI.StepBack();
                    break;
                case GameState.Paused:
                    if (pauseMenu != null) pauseMenu.HandleEscape();
                    break;
                case GameState.Playing:
                    if (hud != null) hud.SetInteractPrompt(string.Empty, false);
                    if (pauseMenu != null) pauseMenu.OpenPause();
                    break;
            }
        }

        private void UpdateRaycast()
        {
            Camera cam = controller != null ? controller.PlayerCamera : Camera.main;
            if (cam == null) return;

            Ray ray = new Ray(cam.transform.position, cam.transform.forward);
            _currentTarget = FindInteractableAlongRay(Physics.RaycastAll(ray, interactDistance, ~0, QueryTriggerInteraction.Collide))
                          ?? FindInteractableAlongRay(Physics.SphereCastAll(ray, 0.08f, interactDistance, ~0, QueryTriggerInteraction.Collide));

            if (hud != null)
            {
                bool hasTarget = _currentTarget != null;
                hud.SetInteractPrompt(hasTarget ? _currentTarget.PromptText : string.Empty, hasTarget);
            }
        }

        private IInteractable FindInteractableAlongRay(RaycastHit[] hits)
        {
            if (hits == null || hits.Length == 0) return null;
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (var hit in hits)
            {
                if (hit.collider == null || hit.collider.transform.IsChildOf(transform)) continue;

                var interactable = hit.collider.GetComponentInParent<IInteractable>();
                if (interactable != null && interactable.CanInteract(this))
                {
                    return interactable;
                }

                // Stop searching behind solid non-trigger geometry (walls, closed doors)
                if (!hit.collider.isTrigger)
                {
                    return null;
                }
            }
            return null;
        }
    }
}
