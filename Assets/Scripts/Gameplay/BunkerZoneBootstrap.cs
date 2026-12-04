using System.Collections;
using BunkerEscape.Core;
using BunkerEscape.UI;
using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public sealed class BunkerZoneBootstrap : MonoBehaviour
    {
        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private PlayerInteractor playerInteractor;
        [SerializeField] private FirstPersonHeldItem heldItem;
        [SerializeField] private GameplayHUDController hud;
        [SerializeField] private Light[] flickeringFluorescents;
        [SerializeField] private AudioClip waterGroanClip;
        [SerializeField] private AudioClip fluorescentHumClip;
        [SerializeField] private AudioClip slamClip;
        [SerializeField] private AudioClip footstepsClip;

        private float[] _baseIntensities;
        private bool _hintDismissed;
        private float _elapsed;

        public void Configure(
            FirstPersonController ctrl,
            PlayerInteractor interactor,
            GameplayHUDController hudCtrl,
            Light[] lights,
            AudioClip groan = null,
            AudioClip hum = null,
            AudioClip slam = null,
            AudioClip steps = null,
            FirstPersonHeldItem held = null)
        {
            playerController = ctrl;
            playerInteractor = interactor;
            heldItem = held;
            hud = hudCtrl;
            flickeringFluorescents = lights;
            waterGroanClip = groan;
            fluorescentHumClip = hum;
            slamClip = slam;
            footstepsClip = steps;
        }

        private IEnumerator Start()
        {
            var flow = GameFlowManager.EnsureExists();
            hud?.BindFlowManager();
            heldItem?.BindFlowManager();
            flow.Audio.RegisterClip("water_groan", waterGroanClip);
            flow.Audio.RegisterClip("fluorescent_hum", fluorescentHumClip);
            flow.Audio.RegisterClip("slam", slamClip);
            flow.Audio.RegisterClip("footsteps", footstepsClip);
            flow.SetState(GameState.Playing);

            if (flickeringFluorescents != null)
            {
                _baseIntensities = new float[flickeringFluorescents.Length];
                for (int i = 0; i < flickeringFluorescents.Length; i++)
                {
                    if (flickeringFluorescents[i] != null) _baseIntensities[i] = flickeringFluorescents[i].intensity;
                }
            }

            flow.Fader.SetImmediate(RetroPalette.FadeBlack, 1f);
            flow.Audio.PlayAmbience("water_groan", 0.50f, "fluorescent_hum", 0.42f);

            // Shot 9 -> Zone 1 continuous 1.0s fade-in from black
            yield return flow.Fader.FadeTo(RetroPalette.FadeBlack, 0f, 1.0f);

            if (hud != null)
            {
                hud.ShowSubtitle("Wait here with him. Keep pressure on that leg... I'll find a way out up ahead.", 4.5f);
                yield return new WaitForSeconds(0.5f);
                hud.SetControlsHintVisible(true);
            }
        }

        private void Update()
        {
            _elapsed += Time.deltaTime;

            if (!_hintDismissed && hud != null && _elapsed > 2.0f)
            {
                bool moved = playerController != null && playerController.DistanceFromSpawn > 1.5f;
                bool interacted = playerInteractor != null && playerInteractor.HasInteractedOnce;
                if (moved || interacted || _elapsed > 14f)
                {
                    _hintDismissed = true;
                    hud.SetControlsHintVisible(false);
                }
            }

            if (flickeringFluorescents != null && _baseIntensities != null)
            {
                for (int i = 0; i < flickeringFluorescents.Length; i++)
                {
                    var lgt = flickeringFluorescents[i];
                    if (lgt == null) continue;
                    float wave = Mathf.PerlinNoise(Time.time * 7.5f + i * 19.3f, 0.2f);
                    float dip = wave < 0.14f ? 0.55f : Mathf.Lerp(0.90f, 1.05f, wave);
                    lgt.intensity = _baseIntensities[i] * dip;
                }
            }
        }
    }
}
