using BunkerEscape.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BunkerEscape.Gameplay
{
    /// <summary>
    /// Renders a Minecraft-style first-person hand and 3D held item in the lower-right foreground
    /// synced with <see cref="PlayerInventory.SelectedItem"/> while in active gameplay.
    /// </summary>
    public sealed class FirstPersonHeldItem : MonoBehaviour
    {
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private Transform rigRoot;
        [SerializeField] private GameObject armVisual;
        [SerializeField] private GameObject redFuseVisual;
        [SerializeField] private GameObject yellowFuseVisual;
        [SerializeField] private GameObject blueFuseVisual;
        [SerializeField] private GameObject detachedWheelVisual;
        [SerializeField] private GameObject lockingPinVisual;
        [SerializeField] private GameObject repairedWheelVisual;
        [SerializeField] private GameObject auxBusLogVisual;
        [SerializeField] private GameObject uvFlashlightVisual;
        [SerializeField] private GameObject singleLadderVisual;
        [SerializeField] private GameObject steelWireVisual;
        [SerializeField] private GameObject doubleLadderVisual;
        [SerializeField] private Light heldFillLight;
        [SerializeField] private Light uvSpotLight;

        private Vector3 _baseLocalPos;
        private Quaternion _baseLocalRot;
        private bool _baseCaptured;
        private float _equipTimer;
        private float _bobPhase;
        private Vector2 _swayOffset;
        private InventoryItemId _lastShownItem = InventoryItemId.None;
        private bool _uvToggleOn = false;

        public bool IsUVLightActive =>
            (GameFlowManager.Instance == null || GameFlowManager.Instance.CurrentState == GameState.Playing) &&
            inventory != null &&
            inventory.SelectedItem == InventoryItemId.UVFlashlight &&
            inventory.HasItem(InventoryItemId.UVFlashlight) &&
            _uvToggleOn;

        public bool ToggleUVLight()
        {
            _uvToggleOn = !_uvToggleOn;
            RefreshVisual(false);
            return _uvToggleOn;
        }

        public void Configure(
            PlayerInventory inv,
            Transform rig,
            GameObject arm,
            GameObject redFuse,
            GameObject yellowFuse,
            GameObject blueFuse,
            GameObject detachedWheel,
            GameObject lockingPin,
            GameObject repairedWheel,
            Light fillLight,
            GameObject auxBusLog = null,
            GameObject uvFlashlight = null,
            Light uvBeam = null,
            GameObject singleLadder = null,
            GameObject steelWire = null,
            GameObject doubleLadder = null)
        {
            inventory = inv;
            rigRoot = rig;
            armVisual = arm;
            redFuseVisual = redFuse;
            yellowFuseVisual = yellowFuse;
            blueFuseVisual = blueFuse;
            detachedWheelVisual = detachedWheel;
            lockingPinVisual = lockingPin;
            repairedWheelVisual = repairedWheel;
            auxBusLogVisual = auxBusLog;
            uvFlashlightVisual = uvFlashlight;
            singleLadderVisual = singleLadder;
            steelWireVisual = steelWire;
            doubleLadderVisual = doubleLadder;
            heldFillLight = fillLight;
            uvSpotLight = uvBeam;
            CaptureBaseTransform();
        }

        private void CaptureBaseTransform()
        {
            if (!_baseCaptured && rigRoot != null)
            {
                _baseLocalPos = rigRoot.localPosition;
                _baseLocalRot = rigRoot.localRotation;
                _baseCaptured = true;
            }
        }

        private void Awake()
        {
            CaptureBaseTransform();
            RefreshVisual(false);
        }

        private void Start()
        {
            BindFlowManager();
            RefreshVisual(false);
        }

        public void BindFlowManager()
        {
            if (GameFlowManager.Instance != null)
            {
                GameFlowManager.Instance.OnStateChanged -= HandleStateChanged;
                GameFlowManager.Instance.OnStateChanged += HandleStateChanged;
            }
            RefreshVisual(false);
        }

        private void OnEnable()
        {
            if (inventory != null)
            {
                inventory.OnSelectionChanged -= HandleSelectionChanged;
                inventory.OnSelectionChanged += HandleSelectionChanged;
                inventory.OnInventoryChanged -= HandleInventoryChanged;
                inventory.OnInventoryChanged += HandleInventoryChanged;
            }
            if (GameFlowManager.Instance != null)
            {
                GameFlowManager.Instance.OnStateChanged -= HandleStateChanged;
                GameFlowManager.Instance.OnStateChanged += HandleStateChanged;
            }
            RefreshVisual(false);
        }

        private void OnDisable()
        {
            if (inventory != null)
            {
                inventory.OnSelectionChanged -= HandleSelectionChanged;
                inventory.OnInventoryChanged -= HandleInventoryChanged;
            }
            if (GameFlowManager.Instance != null)
            {
                GameFlowManager.Instance.OnStateChanged -= HandleStateChanged;
            }
        }

        private void HandleSelectionChanged(InventoryItemId item)
        {
            RefreshVisual(item != InventoryItemId.None && item != _lastShownItem);
        }

        private void HandleInventoryChanged()
        {
            RefreshVisual(false);
        }

        private void HandleStateChanged(GameState state)
        {
            RefreshVisual(false);
        }

        private void RefreshVisual(bool playRaise)
        {
            CaptureBaseTransform();
            bool isPlaying = GameFlowManager.Instance == null || GameFlowManager.Instance.CurrentState == GameState.Playing;
            InventoryItemId selected = inventory != null ? inventory.SelectedItem : InventoryItemId.None;
            bool hasItem = selected != InventoryItemId.None && (inventory == null || inventory.HasItem(selected));
            bool show = isPlaying && hasItem;

            if (rigRoot != null) rigRoot.gameObject.SetActive(show);
            if (armVisual != null) armVisual.SetActive(show);
            if (heldFillLight != null) heldFillLight.enabled = show;

            if (redFuseVisual != null) redFuseVisual.SetActive(show && selected == InventoryItemId.RedFuse);
            if (yellowFuseVisual != null) yellowFuseVisual.SetActive(show && selected == InventoryItemId.YellowFuse);
            if (blueFuseVisual != null) blueFuseVisual.SetActive(show && selected == InventoryItemId.BlueFuse);
            if (detachedWheelVisual != null) detachedWheelVisual.SetActive(show && selected == InventoryItemId.DetachedHandwheel);
            if (lockingPinVisual != null) lockingPinVisual.SetActive(show && selected == InventoryItemId.LockingPin);
            if (repairedWheelVisual != null) repairedWheelVisual.SetActive(show && selected == InventoryItemId.RepairedHatchWheel);
            if (auxBusLogVisual != null) auxBusLogVisual.SetActive(show && selected == InventoryItemId.AuxBusLog);
            bool holdingUV = show && selected == InventoryItemId.UVFlashlight;
            if (uvFlashlightVisual != null) uvFlashlightVisual.SetActive(holdingUV);
            if (uvSpotLight != null) uvSpotLight.enabled = holdingUV && _uvToggleOn;
            if (singleLadderVisual != null) singleLadderVisual.SetActive(show && selected == InventoryItemId.SingleLadder);
            if (steelWireVisual != null) steelWireVisual.SetActive(show && selected == InventoryItemId.SteelWire);
            if (doubleLadderVisual != null) doubleLadderVisual.SetActive(show && selected == InventoryItemId.DoubleSidedLadder);

            if (show && playRaise)
            {
                _equipTimer = 0.18f;
            }
            _lastShownItem = show ? selected : InventoryItemId.None;
        }

        private void Update()
        {
            if (rigRoot == null || !rigRoot.gameObject.activeSelf) return;

            if (_equipTimer > 0f)
            {
                _equipTimer = Mathf.Max(0f, _equipTimer - Time.deltaTime);
            }
            float raiseRatio = _equipTimer / 0.18f;
            float raiseY = -0.16f * raiseRatio * raiseRatio;

            bool moving = false;
            var kb = Keyboard.current;
            if (kb != null)
            {
                moving = kb.wKey.isPressed || kb.sKey.isPressed || kb.aKey.isPressed || kb.dKey.isPressed ||
                         kb.upArrowKey.isPressed || kb.downArrowKey.isPressed || kb.leftArrowKey.isPressed || kb.rightArrowKey.isPressed;
            }

            if (moving)
            {
                _bobPhase += Time.deltaTime * 9.5f;
            }
            else
            {
                _bobPhase += Time.deltaTime * 1.6f;
            }

            float ampX = moving ? 0.012f : 0.002f;
            float ampY = moving ? 0.014f : 0.004f;
            float bobX = Mathf.Cos(_bobPhase * 0.5f) * ampX;
            float bobY = Mathf.Sin(_bobPhase) * ampY;

            Vector2 targetSway = Vector2.zero;
            var mouse = Mouse.current;
            if (mouse != null)
            {
                Vector2 md = mouse.delta.ReadValue();
                targetSway = new Vector2(
                    Mathf.Clamp(-md.x * 0.0007f, -0.022f, 0.022f),
                    Mathf.Clamp(-md.y * 0.0007f, -0.022f, 0.022f));
            }
            _swayOffset = Vector2.Lerp(_swayOffset, targetSway, Time.deltaTime * 10f);

            rigRoot.localPosition = _baseLocalPos + new Vector3(bobX + _swayOffset.x, bobY + raiseY + _swayOffset.y, 0f);
            rigRoot.localRotation = _baseLocalRot * Quaternion.Euler(_swayOffset.y * 85f, _swayOffset.x * -110f, 0f);
        }
    }
}
