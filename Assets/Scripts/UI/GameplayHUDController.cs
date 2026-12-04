using BunkerEscape.Core;
using BunkerEscape.Gameplay;
using UnityEngine;

namespace BunkerEscape.UI
{
    public sealed class GameplayHUDController : MonoBehaviour
    {
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private UnityEngine.UI.Image reticleDot;
        [SerializeField] private UnityEngine.UI.Image reticleRing;
        [SerializeField] private GameObject promptBox;
        [SerializeField] private TMPro.TextMeshProUGUI promptText;
        [SerializeField] private GameObject subtitleBox;
        [SerializeField] private TMPro.TextMeshProUGUI subtitleText;
        [SerializeField] private GameObject inventoryBadge;
        [SerializeField] private TMPro.TextMeshProUGUI inventoryBadgeText;
        [SerializeField] private GameObject controlsHintBox;

        private float _subtitleTimer;
        private CanvasGroup _canvasGroup;

        private void EnsureCanvasGroup()
        {
            if (_canvasGroup == null)
            {
                _canvasGroup = GetComponent<CanvasGroup>();
                if (_canvasGroup == null) _canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }

        public void Configure(
            PlayerInventory inv,
            UnityEngine.UI.Image dot,
            UnityEngine.UI.Image ring,
            GameObject promptObj,
            TMPro.TextMeshProUGUI promptTxt,
            GameObject subObj,
            TMPro.TextMeshProUGUI subTxt,
            GameObject badgeObj,
            TMPro.TextMeshProUGUI badgeTxt,
            GameObject hintObj)
        {
            inventory = inv;
            reticleDot = dot;
            reticleRing = ring;
            promptBox = promptObj;
            promptText = promptTxt;
            subtitleBox = subObj;
            subtitleText = subTxt;
            inventoryBadge = badgeObj;
            inventoryBadgeText = badgeTxt;
            controlsHintBox = hintObj;
        }

        private void Awake()
        {
            if (promptBox != null) promptBox.SetActive(false);
            if (subtitleBox != null) subtitleBox.SetActive(false);
            if (controlsHintBox != null) controlsHintBox.SetActive(false);
            if (reticleRing != null) reticleRing.gameObject.SetActive(false);
        }

        public void BindFlowManager()
        {
            if (GameFlowManager.Instance != null)
            {
                GameFlowManager.Instance.OnStateChanged -= HandleStateChanged;
                GameFlowManager.Instance.OnStateChanged += HandleStateChanged;
                HandleStateChanged(GameFlowManager.Instance.CurrentState);
            }
        }

        private void Start()
        {
            BindFlowManager();
        }

        private void OnEnable()
        {
            if (inventory != null)
            {
                inventory.OnInventoryChanged += RefreshInventoryBadge;
                RefreshInventoryBadge();
            }
            if (GameFlowManager.Instance != null)
            {
                GameFlowManager.Instance.OnStateChanged -= HandleStateChanged;
                GameFlowManager.Instance.OnStateChanged += HandleStateChanged;
            }
        }

        private void OnDisable()
        {
            if (inventory != null) inventory.OnInventoryChanged -= RefreshInventoryBadge;
            if (GameFlowManager.Instance != null)
            {
                GameFlowManager.Instance.OnStateChanged -= HandleStateChanged;
            }
        }

        private void HandleStateChanged(GameState state)
        {
            EnsureCanvasGroup();
            bool show = (state == GameState.Playing);
            _canvasGroup.alpha = show ? 1f : 0f;
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
            if (show) RefreshInventoryBadge();
        }

        public void SetInteractPrompt(string text, bool active)
        {
            if (promptBox != null) promptBox.SetActive(active);
            if (promptText != null) promptText.text = text;
            if (reticleRing != null) reticleRing.gameObject.SetActive(active);
            if (reticleDot != null)
            {
                reticleDot.color = active ? RetroPalette.AccentOchre : new Color(RetroPalette.TextPrimary.r, RetroPalette.TextPrimary.g, RetroPalette.TextPrimary.b, 0.72f);
            }
        }

        public void ShowSubtitle(string text, float duration = 3.8f)
        {
            if (!SettingsData.SubtitlesEnabled || string.IsNullOrEmpty(text)) return;
            if (subtitleText != null) subtitleText.text = text;
            if (subtitleBox != null) subtitleBox.SetActive(true);
            _subtitleTimer = duration;
        }

        public void SetControlsHintVisible(bool visible)
        {
            if (controlsHintBox != null) controlsHintBox.SetActive(visible);
        }

        public void RefreshInventoryBadge()
        {
            int count = inventory != null ? inventory.Count : 0;
            if (inventoryBadge != null) inventoryBadge.SetActive(count > 0);
            if (inventoryBadgeText != null) inventoryBadgeText.text = $"[TAB] INVENTORY ({count})";
        }

        private void Update()
        {
            if (_subtitleTimer > 0f)
            {
                _subtitleTimer -= Time.deltaTime;
                if (_subtitleTimer <= 0f && subtitleBox != null)
                {
                    subtitleBox.SetActive(false);
                }
            }
        }
    }
}
