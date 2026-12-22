using UnityEngine;
using UnityEngine.InputSystem;

namespace MeridianoCero.Player
{
    /// <summary>
    /// Cámara FPS ligera con tilt en Wall-Skim, FOV cinético escalado por velocidad
    /// y recoil procedural de resorte (ideal para no depender de animaciones complejas al inicio).
    /// </summary>
    public class PlayerLookCamera : MonoBehaviour
    {
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private Transform playerBody;
        [SerializeField] private Camera targetCamera;
        [SerializeField] private float mouseSensitivity = 0.14f;
        [SerializeField] private float maxPitchDegrees = 88f;
        [SerializeField] private float recoilRecoverySpeed = 14f;

        private float _pitch;
        private float _currentRoll;
        private Vector2 _recoilOffset;
        private float _fovKick;

        private void Awake()
        {
            if (targetCamera == null)
                targetCamera = GetComponentInChildren<Camera>();

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            if (mouse != null && Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 delta = mouse.delta.ReadValue() * mouseSensitivity;
                _pitch = Mathf.Clamp(_pitch - delta.y, -maxPitchDegrees, maxPitchDegrees);
                if (playerBody != null)
                    playerBody.Rotate(Vector3.up, delta.x, Space.Self);
            }

            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                bool locked = Cursor.lockState == CursorLockMode.Locked;
                Cursor.lockState = locked ? CursorLockMode.None : CursorLockMode.Locked;
                Cursor.visible = locked;
            }

            _recoilOffset = Vector2.Lerp(_recoilOffset, Vector2.zero, recoilRecoverySpeed * Time.deltaTime);
            _fovKick = Mathf.Lerp(_fovKick, 0f, 9f * Time.deltaTime);

            float targetRoll = 0f;
            if (motor != null && motor.IsWallRunning && motor.Config != null)
                targetRoll = motor.WallRunSide * motor.Config.wallRunTiltDegrees;

            _currentRoll = Mathf.Lerp(_currentRoll, targetRoll, 11f * Time.deltaTime);
            transform.localRotation = Quaternion.Euler(_pitch - _recoilOffset.y, _recoilOffset.x, _currentRoll);

            if (targetCamera != null && motor != null && motor.Config != null)
            {
                float speed01 = Mathf.InverseLerp(motor.Config.baseMoveSpeed, motor.Config.softSpeedCap, motor.HorizontalSpeed);
                float targetFov = Mathf.Lerp(motor.Config.baseFov, motor.Config.maxKineticFov, speed01) + _fovKick;
                targetCamera.fieldOfView = Mathf.Lerp(targetCamera.fieldOfView, targetFov, motor.Config.fovLerpSpeed * Time.deltaTime);
            }
        }

        public void AddRecoil(float pitchUp, float yawJitter)
        {
            _recoilOffset.y += pitchUp;
            _recoilOffset.x += Random.Range(-yawJitter, yawJitter);
        }

        public void AddFovKick(float deltaDegrees)
        {
            _fovKick = Mathf.Clamp(_fovKick + deltaDegrees, -14f, 16f);
        }
    }
}
