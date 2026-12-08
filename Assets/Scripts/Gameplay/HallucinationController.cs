using System.Collections;
using BunkerEscape.Core;
using BunkerEscape.UI;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace BunkerEscape.Gameplay
{
    public sealed class HallucinationController : MonoBehaviour
    {
        [SerializeField] private Volume globalVolume;
        [SerializeField] private GameObject daughterSilhouette;
        [SerializeField] private Transform waterFloodSurface;
        [SerializeField] private Light[] redAlertLights;
        [SerializeField] private Camera playerCamera;

        private Vignette _vignette;
        private ChromaticAberration _chromatic;
        private ColorAdjustments _colorAdj;
        private int _level;
        [SerializeField, Min(0.001f)] private float floodRiseSpeed = 0.0100339f;
        [SerializeField, Min(0.1f)] private float firstFloorFillSeconds = 2.5f;
        [SerializeField] private float upperFloorHeight = 3.5f;
        private bool _upperFloorFlooding;
        public bool FloodStarted { get; private set; }
        private float _baseFov = 46f;
        private bool _silhouetteDismissed;

        public int Level => _level;

        public void Configure(Volume vol, GameObject silhouette, Transform waterMesh, Light[] redLights, Camera cam)
        {
            globalVolume = vol;
            daughterSilhouette = silhouette;
            waterFloodSurface = waterMesh;
            redAlertLights = redLights;
            playerCamera = cam;
            if (playerCamera != null) _baseFov = playerCamera.fieldOfView;
            BindProfile();
        }

        private void Awake()
        {
            if (playerCamera != null) _baseFov = playerCamera.fieldOfView;
            BindProfile();
            if (daughterSilhouette != null) daughterSilhouette.SetActive(false);
        }

        private void BindProfile()
        {
            if (globalVolume == null || globalVolume.profile == null) return;
            globalVolume.profile.TryGet(out _vignette);
            globalVolume.profile.TryGet(out _chromatic);
            globalVolume.profile.TryGet(out _colorAdj);
        }

        public void SetLevel(int newLevel, GameplayHUDController hud = null)
        {
            _level = Mathf.Clamp(newLevel, 0, 3);
            if (_vignette != null)
            {
                _vignette.intensity.Override(0.22f + _level * 0.08f);
            }
            if (_chromatic != null)
            {
                _chromatic.intensity.Override(_level >= 2 ? 0.12f * (_level - 1) : 0.02f);
            }
            if (_colorAdj != null)
            {
                _colorAdj.saturation.Override(-14f - _level * 6f);
            }

            if (daughterSilhouette != null && _level == 2 && !_silhouetteDismissed)
            {
                daughterSilhouette.SetActive(true);
            }

            if (_level >= 3 && !FloodStarted)
            {
                FloodStarted = true;
                // Bring the hidden water mesh to the pump-room floor as the flood begins.
                if (waterFloodSurface != null)
                {
                    var surface = waterFloodSurface.position;
                    surface.y = Mathf.Max(0f, surface.y);
                    waterFloodSurface.position = surface;
                }
                var ladder = FindAnyObjectByType<LadderInteractable>(FindObjectsInactive.Include);
                if (ladder != null) ladder.CloseFloodedShaft(transform);
                if (waterFloodSurface != null) StartCoroutine(FloodFirstFloor(hud));
            }
        }

        private IEnumerator FloodFirstFloor(GameplayHUDController hud)
        {
            var flow = GameFlowManager.Instance;
            flow?.Audio.PlaySfx("water_groan", 0.9f);
            float startHeight = waterFloodSurface.position.y;
            float elapsed = 0f;
            while (elapsed < firstFloorFillSeconds)
            {
                elapsed += Time.deltaTime;
                var surface = waterFloodSurface.position;
                surface.y = Mathf.Lerp(startHeight, upperFloorHeight, elapsed / firstFloorFillSeconds);
                waterFloodSurface.position = surface;
                yield return null;
            }

            _upperFloorFlooding = true;
            hud?.ShowSubtitle("NOOO MY FAMILY!... My Sweet Daughter, My Beloved Husband.... I left them both down there...", 5f);
            yield return new WaitForSeconds(4.5f);
            var hatch = FindAnyObjectByType<EscapeHatchInteractable>();
            if (hatch != null) hatch.PlayFloodKnocks();
            hud?.ShowSubtitle("[Three knocks from the hatch overhead]", 2f);
            yield return new WaitForSeconds(2f);
            hud?.ShowSubtitle("The hatch. Someone's up there. I need the ladder... and a wheel that turns.", 5f);
        }

        private void Update()
        {
            if (FloodStarted && waterFloodSurface != null)
            {
                if (_upperFloorFlooding)
                    waterFloodSurface.position += Vector3.up * (floodRiseSpeed * Time.deltaTime);
                if (playerCamera != null && waterFloodSurface.position.y >= playerCamera.transform.position.y)
                    GameFlowManager.Instance?.Drown();
            }

            if (daughterSilhouette != null && daughterSilhouette.activeSelf && playerCamera != null)
            {
                Vector3 toSil = (daughterSilhouette.transform.position + Vector3.up * 1.0f - playerCamera.transform.position).normalized;
                float dot = Vector3.Dot(playerCamera.transform.forward, toSil);
                float dist = Vector3.Distance(playerCamera.transform.position, daughterSilhouette.transform.position);
                if ((dot > 0.96f && dist < 8.5f) || playerCamera.transform.position.y > 1.8f)
                {
                    _silhouetteDismissed = true;
                    daughterSilhouette.SetActive(false);
                }
            }

            if (redAlertLights != null && _level >= 3)
            {
                float pulse = Mathf.PingPong(Time.time * 2.2f, 1f);
                foreach (Light lgt in redAlertLights)
                {
                    if (lgt != null) lgt.intensity = Mathf.Lerp(0.4f, 4.5f, pulse);
                }
            }

            if (playerCamera != null && _level >= 3 && GameFlowManager.Instance != null &&
                GameFlowManager.Instance.CurrentState == GameState.Playing)
            {
                playerCamera.fieldOfView = _baseFov + Mathf.Sin(Time.time * 2.1f) * 1.2f;
            }
        }
    }
}
