using BunkerEscape.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BunkerEscape.Gameplay
{
    public sealed class Zone1Co2System : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        private static readonly Color GreenBarColor = new Color(0.22f, 0.88f, 0.43f, 1f);
        private static readonly Color YellowBarColor = new Color(0.95f, 0.82f, 0.22f, 1f);
        private static readonly Color AmberBarColor = new Color(0.95f, 0.56f, 0.16f, 1f);
        private static readonly Color RedBarColor = new Color(0.95f, 0.18f, 0.18f, 1f);
        private static readonly Color DimBarColor = new Color(0.11f, 0.12f, 0.13f, 1f);

        private static readonly Color LcdAlertBg = new Color(0.14f, 0.03f, 0.03f, 1f);
        private static readonly Color LcdSafeBg = new Color(0.03f, 0.13f, 0.06f, 1f);

        [SerializeField] private VentilationFan zone1Fan;
        [SerializeField] private FuseBoxInteractable fuseBox;
        [SerializeField] private Renderer[] barRenderers;
        [SerializeField] private Renderer warningLightRenderer;
        [SerializeField] private Light warningPointLight;
        [SerializeField] private TextMeshProUGUI lcdStatusText;
        [SerializeField] private TextMeshProUGUI lcdPpmText;
        [SerializeField] private TextMeshProUGUI lcdDoorText;
        [SerializeField] private Image lcdBackground;

        [SerializeField] private float startLevel = 0.50f;
        [SerializeField] private float riseDurationSeconds = 180f;
        [SerializeField] private float purgeDelaySeconds = 1.5f;
        [SerializeField] private float purgeDropDuration = 1.5f;
        [SerializeField] private float safeUnlockThreshold = 0.333f;
        [SerializeField] private float safeTargetLevel = 0.16f;

        private float _co2Level;
        private bool _ventilating;
        private bool _doorUnlocked;
        private bool _gameOverTriggered;
        private float _purgeTimer;
        private float _purgeStartLevel;
        private int _lastLitBars = -1;
        private int _lastDisplayedPpm = -1;
        private bool _lastSafeState;
        private bool _lastVentState;
        private PlayerInteractor _unlockInteractor;

        public float Co2Level => _co2Level;
        public bool IsVentilating => _ventilating;
        public bool IsDoorUnlocked => _doorUnlocked;

        private void Awake()
        {
            _co2Level = Mathf.Clamp01(startLevel);
            _lastLitBars = -1;
            _lastDisplayedPpm = -1;
            RefreshVisuals(force: true);
        }

        public void Configure(
            VentilationFan fan,
            FuseBoxInteractable box,
            Renderer[] bars,
            Renderer warnRend,
            Light warnLight,
            TextMeshProUGUI statusTxt,
            TextMeshProUGUI ppmTxt,
            TextMeshProUGUI doorTxt,
            Image bg)
        {
            zone1Fan = fan;
            fuseBox = box;
            barRenderers = bars;
            warningLightRenderer = warnRend;
            warningPointLight = warnLight;
            lcdStatusText = statusTxt;
            lcdPpmText = ppmTxt;
            lcdDoorText = doorTxt;
            lcdBackground = bg;
            _co2Level = Mathf.Clamp01(startLevel);
            if (Application.isPlaying) RefreshVisuals(force: true);
        }

        public void ActivateVentilation(PlayerInteractor interactor)
        {
            if (_ventilating || _gameOverTriggered) return;
            _ventilating = true;
            _purgeTimer = 0f;
            _purgeStartLevel = _co2Level;
            _unlockInteractor = interactor;
            zone1Fan?.SetRunning(true);
            RefreshVisuals(force: true);
        }

        public void ForceLevelForTest(float level)
        {
            _co2Level = Mathf.Clamp01(level);
            RefreshVisuals(force: true);
        }

        private void Update()
        {
            if (_gameOverTriggered) return;

            var flow = GameFlowManager.Instance;
            if (flow != null && flow.CurrentState != GameState.Playing) return;

            if (!_ventilating)
            {
                float rate = (1f - startLevel) / Mathf.Max(1f, riseDurationSeconds);
                _co2Level = Mathf.Min(1f, _co2Level + rate * Time.deltaTime);

                if (_co2Level >= 1f)
                {
                    _co2Level = 1f;
                    _gameOverTriggered = true;
                    RefreshVisuals(force: true);
                    flow?.TriggerGameOver("CO2 reached critical levels. You lost consciousness.");
                    return;
                }
            }
            else
            {
                _purgeTimer += Time.deltaTime;
                if (_purgeTimer >= purgeDelaySeconds)
                {
                    float dropT = Mathf.Clamp01((_purgeTimer - purgeDelaySeconds) / Mathf.Max(0.1f, purgeDropDuration));
                    float smooth = dropT * dropT * (3f - 2f * dropT);
                    _co2Level = Mathf.Lerp(_purgeStartLevel, safeTargetLevel, smooth);

                    if (!_doorUnlocked && _co2Level <= safeUnlockThreshold)
                    {
                        _doorUnlocked = true;
                        fuseBox?.UnlockBulkheadDoor(_unlockInteractor);
                        RefreshVisuals(force: true);
                    }
                }
            }

            RefreshVisuals(force: false);
        }

        private int ComputeLitBars(float level)
        {
            if (level >= 0.999f) return 6;
            if (level >= 0.833f) return 5;
            if (level >= 0.667f) return 4;
            if (level >= 0.499f) return 3;
            if (level >= 0.333f) return 2;
            if (level >= 0.10f) return 1;
            return 0;
        }

        private static Color GetBarColor(int index)
        {
            if (index <= 1) return GreenBarColor;
            if (index <= 3) return YellowBarColor;
            if (index == 4) return AmberBarColor;
            return RedBarColor;
        }

        private void RefreshVisuals(bool force)
        {
            int litBars = ComputeLitBars(_co2Level);
            int ppm = Mathf.RoundToInt(Mathf.Lerp(450f, 5000f, _co2Level));
            bool isSafe = _doorUnlocked;
            bool isVent = _ventilating;

            if (!force && litBars == _lastLitBars && ppm == _lastDisplayedPpm &&
                isSafe == _lastSafeState && isVent == _lastVentState)
            {
                return;
            }

            _lastLitBars = litBars;
            _lastDisplayedPpm = ppm;
            _lastSafeState = isSafe;
            _lastVentState = isVent;

            if (Application.isPlaying && barRenderers != null)
            {
                for (int i = 0; i < barRenderers.Length; i++)
                {
                    var r = barRenderers[i];
                    if (r == null) continue;
                    bool lit = i < litBars;
                    Color baseCol = lit ? GetBarColor(i) : DimBarColor;
                    Color emCol = lit ? baseCol * (i == 5 ? 2.4f : 1.7f) : Color.black;

                    Material mat = r.material;
                    mat.SetColor(BaseColorId, baseCol);
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor(EmissionColorId, emCol);
                }
            }

            Color statusCol = isSafe ? GreenBarColor : RedBarColor;
            if (Application.isPlaying && warningLightRenderer != null)
            {
                Material mat = warningLightRenderer.material;
                mat.SetColor(BaseColorId, statusCol);
                mat.EnableKeyword("_EMISSION");
                mat.SetColor(EmissionColorId, statusCol * 2.4f);
            }

            if (warningPointLight != null)
            {
                warningPointLight.color = statusCol;
            }

            if (lcdBackground != null)
            {
                lcdBackground.color = isSafe ? LcdSafeBg : LcdAlertBg;
            }

            if (lcdStatusText != null)
            {
                if (isSafe)
                {
                    lcdStatusText.text = "CO2 NORMAL";
                    lcdStatusText.color = GreenBarColor;
                }
                else if (isVent)
                {
                    lcdStatusText.text = "FAN ACTIVE";
                    lcdStatusText.color = YellowBarColor;
                }
                else
                {
                    lcdStatusText.text = "HIGH CO2";
                    lcdStatusText.color = RedBarColor;
                }
            }

            if (lcdPpmText != null)
            {
                lcdPpmText.text = $"{ppm} PPM";
                lcdPpmText.color = isSafe ? GreenBarColor : Color.white;
            }

            if (lcdDoorText != null)
            {
                if (isSafe)
                {
                    lcdDoorText.text = "DOOR UNLOCKED";
                    lcdDoorText.color = GreenBarColor;
                }
                else if (isVent)
                {
                    lcdDoorText.text = "PURGING AIR...";
                    lcdDoorText.color = YellowBarColor;
                }
                else
                {
                    lcdDoorText.text = "DOOR LOCKED";
                    lcdDoorText.color = RedBarColor;
                }
            }
        }
    }
}
