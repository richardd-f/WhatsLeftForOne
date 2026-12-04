using BunkerEscape.Core;
using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public sealed class DialogueInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string promptText = "Check on Family";
        [SerializeField] private string[] lines;
        [SerializeField] private string sfxKey;

        private int _index;

        public void Configure(string prompt, string[] dialogueLines, string optionalSfx = null)
        {
            promptText = prompt;
            lines = dialogueLines;
            sfxKey = optionalSfx;
        }

        public string PromptText => $"[E] {promptText}";

        public bool CanInteract(PlayerInteractor interactor) => lines != null && lines.Length > 0;

        public void Interact(PlayerInteractor interactor)
        {
            if (lines == null || lines.Length == 0) return;
            string line = lines[_index % lines.Length];
            _index++;

            if (!string.IsNullOrEmpty(sfxKey) && GameFlowManager.Instance != null)
            {
                GameFlowManager.Instance.Audio.PlaySfx(sfxKey, 0.45f);
            }

            if (interactor.Hud != null)
            {
                interactor.Hud.ShowSubtitle(line, 4.0f);
            }
        }
    }
}
