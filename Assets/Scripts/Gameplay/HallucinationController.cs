using BunkerEscape.Core;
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
        private float _targetWaterY = -1.6f;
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

        public void SetLevel(int newLevel)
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

            if (_level >= 3)
            {
                _targetWaterY = 3.55f; // Rises up into Zone 3/4 ankle height
            }
        }

        public void TriggerBootFlood()
        {
            _targetWaterY = 3.72f;
        }

        private void Update()
        {
            if (waterFloodSurface != null)
            {
                Vector3 pos = waterFloodSurface.position;
                pos.y = Mathf.MoveTowards(pos.y, _targetWaterY, Time.deltaTime * (_level >= 3 ? 0.45f : 0.1f));
                waterFloodSurface.position = pos;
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
