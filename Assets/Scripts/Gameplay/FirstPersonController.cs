using System;
using System.Collections;
using BunkerEscape.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BunkerEscape.Gameplay
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class FirstPersonController : MonoBehaviour
    {
        [SerializeField] private Camera playerCamera;
        [SerializeField] private float moveSpeed = 3.4f;
        [SerializeField] private float lookSensitivityScale = 0.14f;
        [SerializeField] private float gravity = -18f;
        [SerializeField] private float standingEyeHeight = 1.48f;
        [SerializeField] private float initialPitchDegrees = 1.5f;

        private CharacterController _cc;
        private float _yaw;
        private float _pitch;
        private float _verticalVelocity;
        private float _bobTimer;
        private Vector3 _spawnPosition;
        private bool _isAutoMoving;
        private bool _isSwingingLook;

        public Camera PlayerCamera => playerCamera;
        public float DistanceFromSpawn => Vector3.Distance(
            new Vector3(transform.position.x, 0f, transform.position.z),
            new Vector3(_spawnPosition.x, 0f, _spawnPosition.z));

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
            if (playerCamera == null) playerCamera = GetComponentInChildren<Camera>();
            _spawnPosition = transform.position;
            _yaw = transform.eulerAngles.y;
            _pitch = initialPitchDegrees;
            ApplyLook();
        }

        public void ConfigureReferences(Camera cam)
        {
            playerCamera = cam;
        }

        public void SetInitialPose(Vector3 pos, float yawDeg, float pitchDeg)
        {
            bool wasEnabled = _cc != null && _cc.enabled;
            if (_cc != null) _cc.enabled = false;
            transform.position = pos;
            _spawnPosition = pos;
            _yaw = yawDeg;
            _pitch = pitchDeg;
            if (_cc != null) _cc.enabled = wasEnabled;
            ApplyLook();
        }

        private void Update()
        {
            var flow = GameFlowManager.Instance;
            if (flow != null && flow.CurrentState != GameState.Playing) return;
            if (_isAutoMoving || _isSwingingLook) return;

            HandleLook();
            HandleMove();
        }

        private void HandleLook()
        {
            var mouse = Mouse.current;
            if (mouse == null || playerCamera == null) return;

            Vector2 delta = mouse.delta.ReadValue();
            float sens = SettingsData.MouseSensitivity * lookSensitivityScale;
            _yaw += delta.x * sens;
            float invert = SettingsData.InvertY ? 1f : -1f;
            _pitch = Mathf.Clamp(_pitch + delta.y * sens * invert, -80f, 80f);
            ApplyLook();
        }

        private void ApplyLook()
        {
            transform.rotation = Quaternion.Euler(0f, _yaw, 0f);
            if (playerCamera != null)
            {
                playerCamera.transform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
            }
        }

        private void HandleMove()
        {
            var kb = Keyboard.current;
            Vector2 moveInput = Vector2.zero;
            if (kb != null)
            {
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) moveInput.y += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) moveInput.y -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveInput.x += 1f;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveInput.x -= 1f;
            }
            if (moveInput.sqrMagnitude > 1f) moveInput.Normalize();

            Vector3 move = (transform.right * moveInput.x + transform.forward * moveInput.y) * moveSpeed;

            if (_cc.isGrounded && _verticalVelocity < 0f) _verticalVelocity = -2f;
            _verticalVelocity += gravity * Time.deltaTime;
            move.y = _verticalVelocity;

            _cc.Move(move * Time.deltaTime);

            if (playerCamera != null)
            {
                float speedNorm = moveInput.magnitude;
                if (speedNorm > 0.1f && _cc.isGrounded)
                {
                    _bobTimer += Time.deltaTime * 9.5f;
                    float bobOffset = Mathf.Sin(_bobTimer) * 0.028f;
                    playerCamera.transform.localPosition = new Vector3(0f, standingEyeHeight + bobOffset, 0f);
                }
                else
                {
                    Vector3 cur = playerCamera.transform.localPosition;
                    playerCamera.transform.localPosition = Vector3.Lerp(cur, new Vector3(0f, standingEyeHeight, 0f), Time.deltaTime * 10f);
                }
            }
        }

        public void TeleportAndClimb(Vector3 endPos, float endYawDeg, float duration, Action onComplete = null)
        {
            if (!_isAutoMoving)
            {
                StartCoroutine(ClimbRoutine(endPos, endYawDeg, duration, onComplete));
            }
        }

        private IEnumerator ClimbRoutine(Vector3 endPos, float endYawDeg, float duration, Action onComplete)
        {
            _isAutoMoving = true;
            _cc.enabled = false;
            Vector3 startPos = transform.position;
            float startYaw = _yaw;
            float startPitch = _pitch;
            float t = 0f;

            while (t < duration)
            {
                t += Time.deltaTime;
                float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / duration));
                transform.position = Vector3.Lerp(startPos, endPos, u);
                _yaw = Mathf.LerpAngle(startYaw, endYawDeg, u);
                _pitch = Mathf.Lerp(startPitch, -10f, u);
                ApplyLook();
                yield return null;
            }

            transform.position = endPos;
            _yaw = endYawDeg;
            _pitch = 0f;
            ApplyLook();
            _cc.enabled = true;
            _isAutoMoving = false;
            onComplete?.Invoke();
        }

        public void BlendCameraToTarget(Transform target, float duration, Action onArrived)
        {
            StartCoroutine(FocusRoutine(target.position, target.rotation, duration, onArrived));
        }

        public void RestoreCameraFromTarget(float duration, Action onDone)
        {
            if (playerCamera == null)
            {
                onDone?.Invoke();
                yieldBreakFallback(onDone);
                return;
            }
            StartCoroutine(RestoreRoutine(duration, onDone));
        }

        private void yieldBreakFallback(Action cb) => cb?.Invoke();

        private IEnumerator FocusRoutine(Vector3 worldPos, Quaternion worldRot, float duration, Action onArrived)
        {
            _isSwingingLook = true;
            Vector3 startPos = playerCamera.transform.position;
            Quaternion startRot = playerCamera.transform.rotation;
            float t = 0f;

            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / duration));
                playerCamera.transform.position = Vector3.Lerp(startPos, worldPos, u);
                playerCamera.transform.rotation = Quaternion.Slerp(startRot, worldRot, u);
                yield return null;
            }

            playerCamera.transform.position = worldPos;
            playerCamera.transform.rotation = worldRot;
            onArrived?.Invoke();
        }

        private IEnumerator RestoreRoutine(float duration, Action onDone)
        {
            Vector3 startPos = playerCamera.transform.position;
            Quaternion startRot = playerCamera.transform.rotation;
            Vector3 targetPos = transform.TransformPoint(new Vector3(0f, standingEyeHeight, 0f));
            Quaternion targetRot = transform.rotation * Quaternion.Euler(_pitch, 0f, 0f);
            float t = 0f;

            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / duration));
                playerCamera.transform.position = Vector3.Lerp(startPos, targetPos, u);
                playerCamera.transform.rotation = Quaternion.Slerp(startRot, targetRot, u);
                yield return null;
            }

            playerCamera.transform.localPosition = new Vector3(0f, standingEyeHeight, 0f);
            ApplyLook();
            _isSwingingLook = false;
            onDone?.Invoke();
        }
    }
}
