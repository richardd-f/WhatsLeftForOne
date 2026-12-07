using UnityEngine;

namespace BunkerEscape.Gameplay
{
    public sealed class VentilationFan : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private Transform bladePivot;
        [SerializeField] private Vector3 spinAxis = Vector3.forward;
        [SerializeField] private float maxDegreesPerSecond = 540f;
        [SerializeField] private float spinUpRate = 320f;
        [SerializeField] private bool startRunning = true;
        [SerializeField] private Renderer statusLedRenderer;

        private bool _isRunning;
        private float _currentSpeed;

        public bool IsRunning => _isRunning;
        public float NormalizedSpeed => maxDegreesPerSecond > 0f ? Mathf.Clamp01(_currentSpeed / maxDegreesPerSecond) : 0f;

        private void Awake()
        {
            _isRunning = startRunning;
            _currentSpeed = startRunning ? maxDegreesPerSecond : 0f;
            ApplyLedVisual();
        }

        public void Configure(Transform pivot, bool runOnStart, Renderer ledRenderer = null, Vector3? axis = null)
        {
            bladePivot = pivot;
            startRunning = runOnStart;
            statusLedRenderer = ledRenderer;
            if (axis.HasValue) spinAxis = axis.Value;

            _isRunning = startRunning;
            _currentSpeed = startRunning ? maxDegreesPerSecond : 0f;
            if (Application.isPlaying) ApplyLedVisual();
        }

        public void SetRunning(bool running)
        {
            if (_isRunning == running) return;
            _isRunning = running;
            ApplyLedVisual();
        }

        private void Update()
        {
            if (bladePivot == null) return;
            float target = _isRunning ? maxDegreesPerSecond : 0f;
            _currentSpeed = Mathf.MoveTowards(_currentSpeed, target, spinUpRate * Time.deltaTime);
            if (_currentSpeed > 0.01f)
            {
                bladePivot.Rotate(spinAxis, _currentSpeed * Time.deltaTime, Space.Self);
            }
        }

        private void ApplyLedVisual()
        {
            if (!Application.isPlaying || statusLedRenderer == null) return;
            Color col = _isRunning ? new Color(0.22f, 0.88f, 0.43f, 1f) : new Color(0.55f, 0.08f, 0.08f, 1f);
            Color em = _isRunning ? col * 2.0f : col * 0.6f;
            Material mat = statusLedRenderer.material;
            mat.SetColor(BaseColorId, col);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor(EmissionColorId, em);
        }
    }
}
