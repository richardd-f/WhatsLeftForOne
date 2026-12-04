using System.Collections.Generic;
using BunkerEscape.Core;
using BunkerEscape.Gameplay;
using UnityEngine;

namespace BunkerEscape.UI
{
    public sealed class InventoryUIController : MonoBehaviour
    {
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private GameplayHUDController hud;
        [SerializeField] private UnityEngine.UI.Button[] slotButtons;
        [SerializeField] private TMPro.TextMeshProUGUI[] slotLabels;
        [SerializeField] private UnityEngine.UI.Image[] slotIcons;
        [SerializeField] private TMPro.TextMeshProUGUI itemTitleText;
        [SerializeField] private TMPro.TextMeshProUGUI itemDescText;
        [SerializeField] private UnityEngine.UI.Button combineSlotAButton;
        [SerializeField] private TMPro.TextMeshProUGUI combineSlotALabel;
        [SerializeField] private UnityEngine.UI.Button combineSlotBButton;
        [SerializeField] private TMPro.TextMeshProUGUI combineSlotBLabel;
        [SerializeField] private UnityEngine.UI.Button combineActionButton;
        [SerializeField] private UnityEngine.UI.Button closeButton;
        [SerializeField] private TMPro.TextMeshProUGUI combineFeedbackText;

        private readonly Dictionary<string, Sprite> _iconSprites = new Dictionary<string, Sprite>();
        private InventoryItemId _slotA = InventoryItemId.None;
        private InventoryItemId _slotB = InventoryItemId.None;
        private InventoryItemId _inspected = InventoryItemId.None;

        public void Configure(
            PlayerInventory inv,
            GameplayHUDController hudCtrl,
            UnityEngine.UI.Button[] btns,
            TMPro.TextMeshProUGUI[] labels,
            UnityEngine.UI.Image[] icons,
            TMPro.TextMeshProUGUI titleTmp,
            TMPro.TextMeshProUGUI descTmp,
            UnityEngine.UI.Button cBtnA, TMPro.TextMeshProUGUI cLabelA,
            UnityEngine.UI.Button cBtnB, TMPro.TextMeshProUGUI cLabelB,
            UnityEngine.UI.Button combineBtn,
            UnityEngine.UI.Button closeBtn,
            TMPro.TextMeshProUGUI feedbackTmp)
        {
            inventory = inv;
            hud = hudCtrl;
            slotButtons = btns;
            slotLabels = labels;
            slotIcons = icons;
            itemTitleText = titleTmp;
            itemDescText = descTmp;
            combineSlotAButton = cBtnA;
            combineSlotALabel = cLabelA;
            combineSlotBButton = cBtnB;
            combineSlotBLabel = cLabelB;
            combineActionButton = combineBtn;
            closeButton = closeBtn;
            combineFeedbackText = feedbackTmp;
        }

        public void RegisterIcon(string key, Sprite sprite)
        {
            if (sprite != null && !string.IsNullOrEmpty(key)) _iconSprites[key] = sprite;
        }

        private void Awake()
        {
            if (slotButtons != null)
            {
                for (int i = 0; i < slotButtons.Length; i++)
                {
                    int idx = i;
                    if (slotButtons[i] != null) slotButtons[i].onClick.AddListener(() => OnInventorySlotClicked(idx));
                }
            }
            if (combineSlotAButton != null) combineSlotAButton.onClick.AddListener(() => { _slotA = InventoryItemId.None; RefreshView(); });
            if (combineSlotBButton != null) combineSlotBButton.onClick.AddListener(() => { _slotB = InventoryItemId.None; RefreshView(); });
            if (combineActionButton != null) combineActionButton.onClick.AddListener(OnCombineClicked);
            if (closeButton != null) closeButton.onClick.AddListener(Close);
            gameObject.SetActive(false);
        }

        public void Open(bool workbenchContext)
        {
            _slotA = InventoryItemId.None;
            _slotB = InventoryItemId.None;
            _inspected = inventory != null && inventory.Count > 0 ? inventory.Items[0] : InventoryItemId.None;
            if (combineFeedbackText != null)
            {
                combineFeedbackText.text = workbenchContext
                    ? "Workbench Ready — Click two parts below to assemble them."
                    : "Select an item to inspect or assign to a Combine slot.";
            }
            gameObject.SetActive(true);
            RefreshView();
            GameFlowManager.Instance?.SetState(GameState.InventoryOverlay);
        }

        public void Close()
        {
            gameObject.SetActive(false);
            GameFlowManager.Instance?.SetState(GameState.Playing);
        }

        private void OnInventorySlotClicked(int index)
        {
            if (inventory == null || index < 0 || index >= inventory.Count) return;
            InventoryItemId picked = inventory.Items[index];
            _inspected = picked;

            if (_slotA == InventoryItemId.None && _slotB != picked)
            {
                _slotA = picked;
            }
            else if (_slotB == InventoryItemId.None && _slotA != picked)
            {
                _slotB = picked;
            }
            RefreshView();
        }

        private void OnCombineClicked()
        {
            if (inventory == null) return;
            if (_slotA == InventoryItemId.None || _slotB == InventoryItemId.None)
            {
                if (combineFeedbackText != null) combineFeedbackText.text = "Place two items into Slot 1 and Slot 2 first.";
                return;
            }

            if (inventory.TryCombine(_slotA, _slotB, out InventoryItemId result))
            {
                _slotA = InventoryItemId.None;
                _slotB = InventoryItemId.None;
                _inspected = result;
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("slam", 0.5f);
                if (combineFeedbackText != null) combineFeedbackText.text = $"Crafted: {ItemCatalog.Get(result).DisplayName}!";
                hud?.ShowSubtitle("Assembled Repaired Hatch Wheel. Climb the hatch ladder and crank it open!", 4.2f);
            }
            else
            {
                if (combineFeedbackText != null) combineFeedbackText.text = "These parts don't fit together.";
            }

            RefreshView();
        }

        private void RefreshView()
        {
            int count = inventory != null ? inventory.Count : 0;
            if (slotButtons != null)
            {
                for (int i = 0; i < slotButtons.Length; i++)
                {
                    bool has = i < count;
                    InventoryItemId id = has ? inventory.Items[i] : InventoryItemId.None;
                    ItemMetadata meta = ItemCatalog.Get(id);

                    if (slotLabels != null && i < slotLabels.Length && slotLabels[i] != null)
                    {
                        slotLabels[i].text = has ? meta.DisplayName : "EMPTY";
                        slotLabels[i].color = has ? RetroPalette.TextPrimary : RetroPalette.TextMuted;
                    }
                    if (slotIcons != null && i < slotIcons.Length && slotIcons[i] != null)
                    {
                        slotIcons[i].gameObject.SetActive(has);
                        if (has)
                        {
                            if (_iconSprites.TryGetValue(meta.IconKey, out Sprite sp))
                            {
                                slotIcons[i].sprite = sp;
                                slotIcons[i].color = Color.white;
                            }
                            else
                            {
                                slotIcons[i].color = meta.AccentColor;
                            }
                        }
                    }
                    if (slotButtons[i] != null) slotButtons[i].interactable = has;
                }
            }

            if (_inspected != InventoryItemId.None)
            {
                ItemMetadata meta = ItemCatalog.Get(_inspected);
                if (itemTitleText != null) itemTitleText.text = meta.DisplayName;
                if (itemDescText != null) itemDescText.text = meta.Description;
            }
            else
            {
                if (itemTitleText != null) itemTitleText.text = "NO ITEM SELECTED";
                if (itemDescText != null) itemDescText.text = "Collect fuses, tools, or hatch parts inside the bunker.";
            }

            if (combineSlotALabel != null)
            {
                combineSlotALabel.text = _slotA != InventoryItemId.None ? ItemCatalog.Get(_slotA).DisplayName : "SLOT 1\n(EMPTY)";
            }
            if (combineSlotBLabel != null)
            {
                combineSlotBLabel.text = _slotB != InventoryItemId.None ? ItemCatalog.Get(_slotB).DisplayName : "SLOT 2\n(EMPTY)";
            }
        }
    }
}
