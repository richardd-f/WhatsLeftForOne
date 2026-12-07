using System.Collections;
using BunkerEscape.Core;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace BunkerEscape.UI
{
    public sealed class MeadowEndingController : MonoBehaviour
    {
        [SerializeField] private Camera endingCamera;
        [SerializeField] private Transform fatherStanding;
        [SerializeField] private Transform daughterStanding;
        [SerializeField] private GameObject reunionSubtitleBox;
        [SerializeField] private TextMeshProUGUI reunionSubtitleText;
        [SerializeField] private GameObject creditsPanel;
        [SerializeField] private TextMeshProUGUI statsText;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private Button playAgainButton;
        [SerializeField] private Button quitButton;

        private bool _creditsShown;
        private Vector3 _camStartPos;

        private CanvasGroup _outroBgGroup;
        private CanvasGroup _headlineGroup;
        private RectTransform _headlineRt;
        private Vector2 _headlineBasePos;
        private CanvasGroup _sdgGroup;
        private RectTransform _sdgRt;
        private Vector2 _sdgBasePos;
        private CanvasGroup _creditsGroup;

        public void Configure(
            Camera cam,
            Transform father,
            Transform daughter,
            GameObject subBox,
            TextMeshProUGUI subTxt,
            GameObject creditsObj,
            TextMeshProUGUI statsTmp,
            Button menuBtn,
            Button replayBtn,
            Button quitBtn)
        {
            endingCamera = cam;
            fatherStanding = father;
            daughterStanding = daughter;
            reunionSubtitleBox = subBox;
            reunionSubtitleText = subTxt;
            creditsPanel = creditsObj;
            statsText = statsTmp;
            mainMenuButton = menuBtn;
            playAgainButton = replayBtn;
            quitButton = quitBtn;
        }

        private void Awake()
        {
            if (mainMenuButton != null) mainMenuButton.onClick.AddListener(() => GameFlowManager.Instance?.ReturnToMainMenu());
            if (playAgainButton != null) playAgainButton.onClick.AddListener(() => GameFlowManager.Instance?.StartNewGame());
            if (quitButton != null) quitButton.onClick.AddListener(() => GameFlowManager.Instance?.QuitGame());

            if (creditsPanel != null)
            {
                _creditsGroup = creditsPanel.GetComponent<CanvasGroup>();
                if (_creditsGroup == null) _creditsGroup = creditsPanel.AddComponent<CanvasGroup>();
                _creditsGroup.alpha = 0f;
                creditsPanel.SetActive(false);
            }
            if (reunionSubtitleBox != null) reunionSubtitleBox.SetActive(false);

            BuildOutroOverlay();
        }

        private void BuildOutroOverlay()
        {
            if (_outroBgGroup != null) return;

            Transform canvasParent = creditsPanel != null ? creditsPanel.transform.parent : transform;
            TMP_FontAsset sharedFont = reunionSubtitleText != null && reunionSubtitleText.font != null
                ? reunionSubtitleText.font
                : (statsText != null ? statsText.font : null);

            var bgGo = new GameObject("OutroBlackOverlay", typeof(RectTransform));
            bgGo.transform.SetParent(canvasParent, false);
            if (creditsPanel != null)
            {
                bgGo.transform.SetSiblingIndex(Mathf.Max(0, creditsPanel.transform.GetSiblingIndex()));
            }

            var bgRt = bgGo.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;

            var bgImg = bgGo.AddComponent<Image>();
            bgImg.color = Color.black;
            bgImg.raycastTarget = false;

            _outroBgGroup = bgGo.AddComponent<CanvasGroup>();
            _outroBgGroup.alpha = 0f;
            _outroBgGroup.blocksRaycasts = false;
            _outroBgGroup.interactable = false;

            // Headline: "Save our earth while we can"
            var headGo = new GameObject("OutroHeadlineGroup", typeof(RectTransform));
            headGo.transform.SetParent(bgGo.transform, false);
            _headlineRt = headGo.GetComponent<RectTransform>();
            _headlineRt.anchorMin = new Vector2(0.5f, 0.5f);
            _headlineRt.anchorMax = new Vector2(0.5f, 0.5f);
            _headlineBasePos = new Vector2(0f, 74f);
            _headlineRt.anchoredPosition = _headlineBasePos;
            _headlineRt.sizeDelta = new Vector2(1280f, 120f);
            _headlineGroup = headGo.AddComponent<CanvasGroup>();
            _headlineGroup.alpha = 0f;

            var headTmp = CreateOutroText(headGo.transform, "HeadlineText", "Save our earth while we can",
                54f, RetroPalette.TextPrimary, FontStyles.Bold, sharedFont, Vector2.zero, new Vector2(1280f, 110f));
            headTmp.characterSpacing = 2.5f;

            // SDG 13 group: accent divider + label + connecting message
            var sdgGo = new GameObject("OutroSdgGroup", typeof(RectTransform));
            sdgGo.transform.SetParent(bgGo.transform, false);
            _sdgRt = sdgGo.GetComponent<RectTransform>();
            _sdgRt.anchorMin = new Vector2(0.5f, 0.5f);
            _sdgRt.anchorMax = new Vector2(0.5f, 0.5f);
            _sdgBasePos = new Vector2(0f, -40f);
            _sdgRt.anchoredPosition = _sdgBasePos;
            _sdgRt.sizeDelta = new Vector2(1100f, 220f);
            _sdgGroup = sdgGo.AddComponent<CanvasGroup>();
            _sdgGroup.alpha = 0f;

            var divGo = new GameObject("SdgDivider", typeof(RectTransform));
            divGo.transform.SetParent(sdgGo.transform, false);
            var divRt = divGo.GetComponent<RectTransform>();
            divRt.anchorMin = new Vector2(0.5f, 0.5f);
            divRt.anchorMax = new Vector2(0.5f, 0.5f);
            divRt.anchoredPosition = new Vector2(0f, 48f);
            divRt.sizeDelta = new Vector2(260f, 2f);
            var divImg = divGo.AddComponent<Image>();
            divImg.color = new Color(0.30f, 0.62f, 0.36f, 0.9f);
            divImg.raycastTarget = false;

            var sdgLabelTmp = CreateOutroText(sdgGo.transform, "SdgLabel", "SDG 13  •  CLIMATE ACTION",
                24f, new Color(0.38f, 0.80f, 0.46f, 1f), FontStyles.Bold, sharedFont, new Vector2(0f, 2f), new Vector2(960f, 44f));
            sdgLabelTmp.characterSpacing = 5f;

            var sdgBodyTmp = CreateOutroText(sdgGo.transform, "SdgBody",
                "Climate resilience begins before disaster strikes.\nProtect our planet, protect each other.",
                24f, new Color(0.84f, 0.86f, 0.84f, 1f), FontStyles.Normal, sharedFont, new Vector2(0f, -76f), new Vector2(980f, 96f));
            sdgBodyTmp.textWrappingMode = TextWrappingModes.Normal;
        }

        private static TextMeshProUGUI CreateOutroText(
            Transform parent,
            string name,
            string text,
            float fontSize,
            Color color,
            FontStyles style,
            TMP_FontAsset font,
            Vector2 anchoredPos,
            Vector2 sizeDelta)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;

            var tmp = go.AddComponent<TextMeshProUGUI>();
            if (font != null) tmp.font = font;
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.fontStyle = style;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;
            return tmp;
        }

        private IEnumerator Start()
        {
            var flow = GameFlowManager.EnsureExists();
            flow.SetState(GameState.Ending);
            BuildOutroOverlay();

            if (endingCamera != null) _camStartPos = endingCamera.transform.position;
            flow.Fader.SetImmediate(RetroPalette.WarmSunlight, 1f);
            yield return flow.Fader.FadeTo(RetroPalette.WarmSunlight, 0f, 1.5f);

            if (reunionSubtitleBox != null && reunionSubtitleText != null && SettingsData.SubtitlesEnabled)
            {
                reunionSubtitleText.text = "Daughter & Father: \"Mom! Over here! We waited for you!\"";
                reunionSubtitleBox.SetActive(true);
            }

            float elapsed = 0f;
            while (elapsed < 6.8f && !_creditsShown)
            {
                elapsed += Time.deltaTime;
                if (endingCamera != null)
                {
                    float step = Mathf.SmoothStep(0f, 3.2f, Mathf.Clamp01(elapsed / 6.8f));
                    endingCamera.transform.position = _camStartPos + Vector3.forward * step + Vector3.up * (Mathf.Sin(elapsed * 5f) * 0.025f);
                }

                if (elapsed > 3.0f && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                {
                    break;
                }
                yield return null;
            }

            if (reunionSubtitleBox != null) reunionSubtitleBox.SetActive(false);

            // Dramatic transition to black outro
            yield return FadeCanvasGroup(_outroBgGroup, 0f, 1f, 1.6f);
            yield return WaitSecondsOrSkip(0.8f);

            // Headline entrance ("Save our earth while we can")
            yield return FadeAndSlideGroup(_headlineGroup, _headlineRt,
                _headlineBasePos + Vector2.down * 18f, _headlineBasePos, 0f, 1f, 1.5f);
            yield return WaitSecondsOrSkip(1.2f);

            // Staggered SDG 13 entrance
            yield return FadeAndSlideGroup(_sdgGroup, _sdgRt,
                _sdgBasePos + Vector2.down * 14f, _sdgBasePos, 0f, 1f, 1.4f);
            yield return WaitSecondsOrSkip(3.8f);

            // Dramatic simultaneous exit of headline + SDG 13 text
            yield return FadeAndSlideTwoGroups(
                _headlineGroup, _headlineRt, _headlineBasePos, _headlineBasePos + Vector2.up * 10f,
                _sdgGroup, _sdgRt, _sdgBasePos, _sdgBasePos + Vector2.up * 10f,
                1f, 0f, 1.6f);
            yield return new WaitForSeconds(0.6f);

            yield return ShowCreditsRoutine(flow);
        }

        private void Update()
        {
            float wave = Mathf.Sin(Time.time * 4.2f) * 8f;
            if (daughterStanding != null)
            {
                daughterStanding.localPosition = new Vector3(daughterStanding.localPosition.x, Mathf.Abs(Mathf.Sin(Time.time * 4.2f)) * 0.08f, daughterStanding.localPosition.z);
            }
            if (fatherStanding != null)
            {
                fatherStanding.localRotation = Quaternion.Euler(0f, 180f + wave * 0.4f, 0f);
            }
        }

        private static IEnumerator WaitSecondsOrSkip(float seconds)
        {
            float elapsed = 0f;
            while (elapsed < seconds)
            {
                elapsed += Time.deltaTime;
                if (elapsed > 0.25f && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                {
                    yield break;
                }
                yield return null;
            }
        }

        private static IEnumerator FadeCanvasGroup(CanvasGroup group, float from, float to, float duration)
        {
            if (group == null) yield break;
            float elapsed = 0f;
            group.alpha = from;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / Mathf.Max(0.01f, duration)));
                group.alpha = Mathf.Lerp(from, to, t);
                yield return null;
            }
            group.alpha = to;
        }

        private static IEnumerator FadeAndSlideGroup(
            CanvasGroup group,
            RectTransform rt,
            Vector2 fromPos,
            Vector2 toPos,
            float fromAlpha,
            float toAlpha,
            float duration)
        {
            if (group == null || rt == null) yield break;
            float elapsed = 0f;
            group.alpha = fromAlpha;
            rt.anchoredPosition = fromPos;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / Mathf.Max(0.01f, duration)));
                group.alpha = Mathf.Lerp(fromAlpha, toAlpha, t);
                rt.anchoredPosition = Vector2.Lerp(fromPos, toPos, t);
                yield return null;
            }
            group.alpha = toAlpha;
            rt.anchoredPosition = toPos;
        }

        private static IEnumerator FadeAndSlideTwoGroups(
            CanvasGroup g1, RectTransform r1, Vector2 p1From, Vector2 p1To,
            CanvasGroup g2, RectTransform r2, Vector2 p2From, Vector2 p2To,
            float fromAlpha, float toAlpha, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / Mathf.Max(0.01f, duration)));
                float a = Mathf.Lerp(fromAlpha, toAlpha, t);
                if (g1 != null) g1.alpha = a;
                if (r1 != null) r1.anchoredPosition = Vector2.Lerp(p1From, p1To, t);
                if (g2 != null) g2.alpha = a;
                if (r2 != null) r2.anchoredPosition = Vector2.Lerp(p2From, p2To, t);
                yield return null;
            }
            if (g1 != null) g1.alpha = toAlpha;
            if (r1 != null) r1.anchoredPosition = p1To;
            if (g2 != null) g2.alpha = toAlpha;
            if (r2 != null) r2.anchoredPosition = p2To;
        }

        private IEnumerator ShowCreditsRoutine(GameFlowManager flow)
        {
            if (_creditsShown) yield break;
            _creditsShown = true;

            int secs = Mathf.Max(1, Mathf.RoundToInt(flow.RunElapsedSeconds));
            int mins = secs / 60;
            int rem = secs % 60;
            int solved = Mathf.Clamp(flow.PuzzlesSolvedCount, 0, 4);

            if (statsText != null)
            {
                statsText.text = $"ESCAPE TIME: {mins:00}:{rem:00}   |   PUZZLES SOLVED: {solved} / 4";
            }

            if (creditsPanel != null)
            {
                creditsPanel.SetActive(true);
                if (_creditsGroup == null)
                {
                    _creditsGroup = creditsPanel.GetComponent<CanvasGroup>() ?? creditsPanel.AddComponent<CanvasGroup>();
                }
                _creditsGroup.alpha = 0f;
            }

            flow.SetState(GameState.Credits);
            yield return FadeCanvasGroup(_creditsGroup, 0f, 1f, 0.9f);
        }
    }
}
