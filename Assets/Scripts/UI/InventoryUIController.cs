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
        [SerializeField] private UnityEngine.UI.Image[] slotSelectionBorders;
        [SerializeField] private TMPro.TextMeshProUGUI itemTitleText;
        [SerializeField] private TMPro.TextMeshProUGUI itemDescText;
        [SerializeField] private UnityEngine.UI.Button readDocumentButton;
        [SerializeField] private UnityEngine.UI.Button closeButton;
        [SerializeField] private TMPro.TextMeshProUGUI combineFeedbackText;
        [SerializeField] private NoteOverlayController noteOverlay;
        [SerializeField] private Texture2D auxBusLogFront;
        [SerializeField] private Texture2D auxBusLogBack;

        [SerializeField] private Sprite redFuseIcon;
        [SerializeField] private Sprite yellowFuseIcon;
        [SerializeField] private Sprite blueFuseIcon;
        [SerializeField] private Sprite handwheelIcon;
        [SerializeField] private Sprite lockingPinIcon;
        [SerializeField] private Sprite repairedWheelIcon;
        [SerializeField] private Sprite paperNoteIcon;
        [SerializeField] private Sprite uvFlashlightIcon;

        private static readonly Color SelectedSlotTint = new Color(0.18f, 0.19f, 0.16f, 1f);

        public void Configure(
            PlayerInventory inv,
            GameplayHUDController hudCtrl,
            UnityEngine.UI.Button[] btns,
            TMPro.TextMeshProUGUI[] labels,
            UnityEngine.UI.Image[] icons,
            UnityEngine.UI.Image[] borders,
            TMPro.TextMeshProUGUI titleTmp,
            TMPro.TextMeshProUGUI descTmp,
            UnityEngine.UI.Button closeBtn,
            TMPro.TextMeshProUGUI feedbackTmp,
            NoteOverlayController noteCtrl = null,
            UnityEngine.UI.Button readDocBtn = null,
            Texture2D busFront = null,
            Texture2D busBack = null)
        {
            inventory = inv;
            hud = hudCtrl;
            slotButtons = btns;
            slotLabels = labels;
            slotIcons = icons;
            slotSelectionBorders = borders;
            itemTitleText = titleTmp;
            itemDescText = descTmp;
            closeButton = closeBtn;
            combineFeedbackText = feedbackTmp;
            noteOverlay = noteCtrl;
            readDocumentButton = readDocBtn;
            auxBusLogFront = busFront;
            auxBusLogBack = busBack;
        }

        public void RegisterIcon(string key, Sprite sprite)
        {
            if (sprite == null || string.IsNullOrEmpty(key)) return;
            switch (key)
            {
                case "Icon_RedFuse": redFuseIcon = sprite; break;
                case "Icon_YellowFuse": yellowFuseIcon = sprite; break;
                case "Icon_BlueFuse": blueFuseIcon = sprite; break;
                case "Icon_Handwheel": handwheelIcon = sprite; break;
                case "Icon_LockingPin": lockingPinIcon = sprite; break;
                case "Icon_RepairedWheel": repairedWheelIcon = sprite; break;
                case "Icon_PaperNote": paperNoteIcon = sprite; break;
                case "Icon_UVFlashlight": uvFlashlightIcon = sprite; break;
            }
        }

        private Sprite GetIconSprite(InventoryItemId id)
        {
            return id switch
            {
                InventoryItemId.RedFuse => redFuseIcon,
                InventoryItemId.YellowFuse => yellowFuseIcon,
                InventoryItemId.BlueFuse => blueFuseIcon,
                InventoryItemId.DetachedHandwheel => handwheelIcon,
                InventoryItemId.LockingPin => lockingPinIcon,
                InventoryItemId.RepairedHatchWheel => repairedWheelIcon,
                InventoryItemId.AuxBusLog => paperNoteIcon,
                InventoryItemId.UVFlashlight => uvFlashlightIcon,
                _ => null
            };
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
            if (readDocumentButton != null) readDocumentButton.onClick.AddListener(OpenAuxBusLogFromInventory);
            if (closeButton != null) closeButton.onClick.AddListener(Close);
            gameObject.SetActive(false);
        }

        public void OpenAuxBusLogFromGameplay()
        {
            if (noteOverlay == null) return;
            noteOverlay.OpenPages(
                "AUXILIARY BUS LOG — SHEET 4",
                new[] { auxBusLogFront, auxBusLogBack },
                new[] { "FRONT (1 / 2)", "BACK (2 / 2)" });
        }

        private void OpenAuxBusLogFromInventory()
        {
            if (noteOverlay == null) return;
            gameObject.SetActive(false);
            noteOverlay.OpenPages(
                "AUXILIARY BUS LOG — SHEET 4",
                new[] { auxBusLogFront, auxBusLogBack },
                new[] { "FRONT (1 / 2)", "BACK (2 / 2)" },
                () =>
                {
                    gameObject.SetActive(true);
                    RefreshView();
                    GameFlowManager.Instance?.SetState(GameState.InventoryOverlay);
                });
        }

        public void Open(bool workbenchContext)
        {
            if (combineFeedbackText != null)
            {
                combineFeedbackText.color = RetroPalette.AccentOchre;
                combineFeedbackText.text = workbenchContext
                    ? "Workbench Ready — Click two parts to assemble."
                    : "Select an item to hold it, or click two parts to combine.";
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

            InventoryItemId clicked = inventory.Items[index];
            InventoryItemId current = inventory.SelectedItem;

            if (current != InventoryItemId.None && current != clicked && inventory.CanCombine(current, clicked))
            {
                if (inventory.TryCombine(current, clicked, out InventoryItemId result))
                {
                    if (GameFlowManager.Instance != null) GameFlowManager.Instance.Audio.PlaySfx("slam", 0.5f);
                    if (combineFeedbackText != null)
                    {
                        combineFeedbackText.color = RetroPalette.AccentGreen;
                        combineFeedbackText.text = $"Combined! Created: {ItemCatalog.Get(result).DisplayName}";
                    }
                    hud?.ShowSubtitle("Assembled Repaired Hatch Wheel. Climb the hatch ladder and crank it open!", 4.2f);
                }
            }
            else if (current == clicked)
            {
                inventory.SelectItem(InventoryItemId.None);
                if (combineFeedbackText != null)
                {
                    combineFeedbackText.color = RetroPalette.TextSecondary;
                    combineFeedbackText.text = "Item stowed. Click any item to hold it.";
                }
            }
            else
            {
                inventory.SelectItem(clicked);
                if (combineFeedbackText != null)
                {
                    combineFeedbackText.color = RetroPalette.AccentOchre;
                    if (clicked == InventoryItemId.DetachedHandwheel && inventory.HasItem(InventoryItemId.LockingPin))
                    {
                        combineFeedbackText.text = "Holding Detached Hatch Handwheel — click Steel Locking Pin to combine!";
                    }
                    else if (clicked == InventoryItemId.LockingPin && inventory.HasItem(InventoryItemId.DetachedHandwheel))
                    {
                        combineFeedbackText.text = "Holding Steel Locking Pin — click Detached Hatch Handwheel to combine!";
                    }
                    else
                    {
                        combineFeedbackText.text = $"Holding: {ItemCatalog.Get(clicked).DisplayName}";
                    }
                }
            }

            RefreshView();
        }

        private void RefreshView()
        {
            int count = inventory != null ? inventory.Count : 0;
            InventoryItemId selected = inventory != null ? inventory.SelectedItem : InventoryItemId.None;

            if (slotButtons != null)
            {
                for (int i = 0; i < slotButtons.Length; i++)
                {
                    bool has = i < count;
                    InventoryItemId id = has ? inventory.Items[i] : InventoryItemId.None;
                    ItemMetadata meta = ItemCatalog.Get(id);
                    bool isSelected = has && id == selected;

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
                            Sprite sp = GetIconSprite(id);
                            if (sp != null)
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
                    if (slotSelectionBorders != null && i < slotSelectionBorders.Length && slotSelectionBorders[i] != null)
                    {
                        slotSelectionBorders[i].gameObject.SetActive(isSelected);
                    }
                    if (slotButtons[i] != null)
                    {
                        slotButtons[i].interactable = has;
                        var bg = slotButtons[i].GetComponent<UnityEngine.UI.Image>();
                        if (bg != null)
                        {
                            bg.color = isSelected ? SelectedSlotTint : RetroPalette.PanelMid;
                        }
                    }
                }
            }

            if (readDocumentButton != null)
            {
                readDocumentButton.gameObject.SetActive(selected == InventoryItemId.AuxBusLog);
            }

            if (selected != InventoryItemId.None)
            {
                ItemMetadata meta = ItemCatalog.Get(selected);
                if (itemTitleText != null) itemTitleText.text = meta.DisplayName;
                if (itemDescText != null) itemDescText.text = meta.Description;
            }
            else
            {
                if (itemTitleText != null) itemTitleText.text = "NO ITEM SELECTED";
                if (itemDescText != null) itemDescText.text = "Collect fuses, tools, or hatch parts inside the bunker. Click a slot to equip it.";
            }
        }
    }
}
