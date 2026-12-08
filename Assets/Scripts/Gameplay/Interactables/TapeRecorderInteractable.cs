using BunkerEscape.Core;
using UnityEngine;

namespace BunkerEscape.Gameplay.Interactables
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class TapeRecorderInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private AudioSource speaker;
        [SerializeField] private GameObject playbackLamp;
        [SerializeField] private Transform[] reelHubs;

        public void Configure(AudioSource source, GameObject lamp, Transform[] hubs)
        {
            speaker = source;
            playbackLamp = lamp;
            reelHubs = hubs;
            playbackLamp.SetActive(false);
        }

        public string PromptText => speaker.isPlaying ? "Coast Radio bulletin playing" : "[E] Play Coast Radio tape";
        public bool CanInteract(PlayerInteractor player) => speaker != null && speaker.clip != null;

        public void Interact(PlayerInteractor player)
        {
            if (!CanInteract(player) || speaker.isPlaying) return;
            speaker.volume = SettingsData.MasterVolume * SettingsData.VoiceVolume;
            speaker.Play();
            playbackLamp.SetActive(true);
        }

        private void Update()
        {
            bool playing = speaker.isPlaying;
            if (playbackLamp.activeSelf != playing) playbackLamp.SetActive(playing);
            if (!playing) return;
            speaker.volume = SettingsData.MasterVolume * SettingsData.VoiceVolume;
            foreach (var hub in reelHubs) hub.Rotate(0f, 85f * Time.unscaledDeltaTime, 0f, Space.Self);
        }
    }
}

