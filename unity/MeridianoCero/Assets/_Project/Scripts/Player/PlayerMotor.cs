using MeridianoCero.Core;
using MeridianoCero.Data;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MeridianoCero.Player
{
    /// <summary>
    /// Controlador cinético principal de Vesper sobre CharacterController.
    /// Implementa Coyote Time, Jump Buffer, Coil-Slide (resorte de tensión),
    /// Coil-Hop con preservación de momento, Wall-Skim en placas de latón y Double-Tick.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMotor : MonoBehaviour
    {
        [Header("Config & Masks")]
        [SerializeField] private MovementConfigSO config;
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private LayerMask groundMask = ~0;
        [SerializeField] private LayerMask wallRunMask;
        [SerializeField] private ProgressionState progression;

        [Header("Debug Read-Only")]
        [SerializeField] private bool isGrounded;
        [SerializeField] private bool isSliding;
        [SerializeField] private bool isWallRunning;
        [SerializeField] private float coilTension;

        public Vector3 Velocity => _velocity;
        public float HorizontalSpeed => new Vector3(_velocity.x, 0f, _velocity.z).magnitude;
        public bool IsGrounded => isGrounded;
        public bool IsSliding => isSliding;
        public bool IsWallRunning => isWallRunning;
        public int WallRunSide => _wallRunSide; // -1 izquierda, 0 ninguno, +1 derecha
        public Vector3 WallNormal => _wallNormal;
        public float CoilTension => coilTension;
        public MovementConfigSO Config => config;

        private CharacterController _controller;
        private Vector3 _velocity;
        private Vector3 _groundNormal = Vector3.up;
        private Vector3 _wallNormal;
        private int _wallRunSide;
        private float _coyoteTimer;
        private float _jumpBufferTimer;
        private float _wallRegrabTimer;
        private int _airJumpsRemaining;
        private float _standEyeHeight;
        private float _slideEyeHeight;
        private bool _externalControlActive;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if (config != null)
            {
                _controller.height = config.standingHeight;
                _controller.radius = config.capsuleRadius;
                _controller.center = Vector3.up * (config.standingHeight * 0.5f);
                _standEyeHeight = config.standingHeight - 0.15f;
                _slideEyeHeight = config.slideHeight - 0.12f;
            }
            if (progression == null)
                progression = GetComponent<ProgressionState>();
        }

        private void Update()
        {
            if (config == null || _externalControlActive)
                return;

            Keyboard kb = Keyboard.current;
            Vector2 moveInput = ReadMoveInput(kb);
            bool crouchHeld = kb != null && (kb.leftCtrlKey.isPressed || kb.cKey.isPressed);
            bool jumpPressed = kb != null && kb.spaceKey.wasPressedThisFrame;

            if (jumpPressed)
                _jumpBufferTimer = config.jumpBufferTime;
            else
                _jumpBufferTimer = Mathf.Max(0f, _jumpBufferTimer - Time.deltaTime);

            _wallRegrabTimer = Mathf.Max(0f, _wallRegrabTimer - Time.deltaTime);

            UpdateGroundState();
            UpdateWallRunState(moveInput);
            UpdateSlideAndCoilTension(crouchHeld, moveInput);

            Vector3 wishDir = transform.right * moveInput.x + transform.forward * moveInput.y;
            if (wishDir.sqrMagnitude > 1f) wishDir.Normalize();

            if (isGrounded)
            {
                ApplyGroundMovement(wishDir);
            }
            else if (isWallRunning)
            {
                ApplyWallRunMovement(wishDir);
            }
            else
            {
                ApplyAirMovement(wishDir);
            }

            TryConsumeJump();
            ApplyGravity();

            _controller.Move(_velocity * Time.deltaTime);

            // Actualizar altura de cámara suavemente durante Coil-Slide.
            if (cameraPivot != null)
            {
                float targetEyeY = isSliding ? _slideEyeHeight : _standEyeHeight;
                Vector3 lp = cameraPivot.localPosition;
                lp.y = Mathf.Lerp(lp.y, targetEyeY, 14f * Time.deltaTime);
                cameraPivot.localPosition = lp;
            }

            GameEvents.RaisePlayerSpeedChanged(HorizontalSpeed);
            GameEvents.RaiseCoilTensionChanged(coilTension);
        }

        private static Vector2 ReadMoveInput(Keyboard kb)
        {
            if (kb == null) return Vector2.zero;
            float x = (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f);
            float y = (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f);
            return new Vector2(x, y);
        }

        private void UpdateGroundState()
        {
            Vector3 origin = transform.position + Vector3.up * (_controller.radius + 0.08f);
            float checkDist = 0.22f;
            bool hitGround = Physics.SphereCast(
                origin,
                _controller.radius * 0.9f,
                Vector3.down,
                out RaycastHit hit,
                checkDist,
                groundMask,
                QueryTriggerInteraction.Ignore);

            isGrounded = hitGround && _velocity.y <= 1.2f;
            if (isGrounded)
            {
                _groundNormal = hit.normal;
                _coyoteTimer = config.coyoteTime;
                _airJumpsRemaining = CanUseWallSkim() ? config.maxAirJumps : 0;
                if (_velocity.y < 0f)
                    _velocity.y = -2.5f;
            }
            else
            {
                _groundNormal = Vector3.up;
                _coyoteTimer = Mathf.Max(0f, _coyoteTimer - Time.deltaTime);
            }
        }

        private void UpdateWallRunState(Vector2 moveInput)
        {
            if (isGrounded || !CanUseWallSkim() || _wallRegrabTimer > 0f || moveInput.y <= 0.1f)
            {
                isWallRunning = false;
                _wallRunSide = 0;
                return;
            }

            Vector3 chest = transform.position + Vector3.up * 1.0f;
            bool hitRight = Physics.SphereCast(chest, 0.28f, transform.right, out RaycastHit rightHit, config.wallCheckDistance, wallRunMask, QueryTriggerInteraction.Ignore);
            bool hitLeft = Physics.SphereCast(chest, 0.28f, -transform.right, out RaycastHit leftHit, config.wallCheckDistance, wallRunMask, QueryTriggerInteraction.Ignore);

            if (hitRight)
            {
                EnterWallRun(rightHit.normal, 1);
            }
            else if (hitLeft)
            {
                EnterWallRun(leftHit.normal, -1);
            }
            else
            {
                isWallRunning = false;
                _wallRunSide = 0;
            }
        }

        private void EnterWallRun(Vector3 normal, int side)
        {
            if (!isWallRunning)
            {
                _airJumpsRemaining = config.maxAirJumps;
                _velocity.y = Mathf.Max(_velocity.y, 1.5f);
            }
            isWallRunning = true;
            _wallNormal = normal;
            _wallRunSide = side;
        }

        private void UpdateSlideAndCoilTension(bool crouchHeld, Vector2 moveInput)
        {
            bool slideUnlocked = progression == null || progression.HasAbility(AbilityId.CoilSlide);
            float hSpeed = HorizontalSpeed;

            if (slideUnlocked && isGrounded && crouchHeld && (hSpeed >= config.minSlideSpeed || isSliding))
            {
                if (!isSliding)
                {
                    isSliding = true;
                    SetCapsuleHeight(config.slideHeight);
                }

                float slopeAngle = Vector3.Angle(_groundNormal, Vector3.up);
                Vector3 downSlope = Vector3.ProjectOnPlane(Vector3.down, _groundNormal).normalized;
                float movingDownSlope = slopeAngle > 5f ? Mathf.Max(0f, Vector3.Dot(_velocity.normalized, downSlope)) : 0f;

                if (movingDownSlope > 0.1f)
                {
                    _velocity += downSlope * (config.slopeSlideAcceleration * Time.deltaTime);
                    coilTension = Mathf.Clamp01(coilTension + config.coilChargeRate * config.coilSlopeBonusMultiplier * Time.deltaTime);
                }
                else
                {
                    coilTension = Mathf.Clamp01(coilTension + config.coilChargeRate * Time.deltaTime);
                }
            }
            else
            {
                if (isSliding)
                {
                    isSliding = false;
                    SetCapsuleHeight(config.standingHeight);
                }
                coilTension = Mathf.MoveTowards(coilTension, 0f, 1.6f * Time.deltaTime);
            }
        }

        private void ApplyGroundMovement(Vector3 wishDir)
        {
            Vector3 horiz = new Vector3(_velocity.x, 0f, _velocity.z);
            float friction = isSliding ? config.slideFriction : config.groundFriction;
            float drop = horiz.magnitude * friction * Time.deltaTime;
            float newSpeed = Mathf.Max(0f, horiz.magnitude - drop);
            if (horiz.sqrMagnitude > 0.0001f)
                horiz *= newSpeed / horiz.magnitude;

            if (!isSliding)
            {
                float targetSpeed = (progression != null && progression.HasAbility(AbilityId.CoilSlide))
                    ? config.sprintSpeed
                    : config.baseMoveSpeed;

                float currentInDir = Vector3.Dot(horiz, wishDir);
                float addSpeed = targetSpeed - currentInDir;
                if (addSpeed > 0f)
                {
                    float accel = Mathf.Min(addSpeed, config.groundAcceleration * Time.deltaTime);
                    horiz += wishDir * accel;
                }
            }
            else
            {
                // Ligero steer lateral en Coil-Slide sin perder momento.
                horiz += wishDir * (config.airAcceleration * 0.45f * Time.deltaTime);
            }

            horiz = Vector3.ClampMagnitude(horiz, config.softSpeedCap);
            _velocity.x = horiz.x;
            _velocity.z = horiz.z;
        }

        private void ApplyWallRunMovement(Vector3 wishDir)
        {
            Vector3 wallForward = Vector3.Cross(_wallNormal, Vector3.up).normalized;
            if (Vector3.Dot(wallForward, transform.forward) < 0f)
                wallForward = -wallForward;

            float speed = Mathf.Clamp(Mathf.Max(HorizontalSpeed * config.wallRunSpeedBoost, config.sprintSpeed * 1.08f), config.sprintSpeed, config.softSpeedCap);
            Vector3 alongWall = wallForward * speed;
            _velocity.x = Mathf.Lerp(_velocity.x, alongWall.x, 12f * Time.deltaTime);
            _velocity.z = Mathf.Lerp(_velocity.z, alongWall.z, 12f * Time.deltaTime);
            _velocity.y = Mathf.Max(_velocity.y, -1.2f);
        }

        private void ApplyAirMovement(Vector3 wishDir)
        {
            // Air-strafe estilo Source: nunca recorta el exceso de velocidad por debajo del impulso actual.
            Vector3 horiz = new Vector3(_velocity.x, 0f, _velocity.z);
            float wishSpeed = Mathf.Min(config.sprintSpeed, config.softSpeedCap);
            float currentInDir = Vector3.Dot(horiz, wishDir);
            float addSpeed = wishSpeed - currentInDir;
            if (addSpeed > 0f)
            {
                float accel = Mathf.Min(addSpeed, config.airAcceleration * Time.deltaTime);
                horiz += wishDir * accel;
            }
            horiz = Vector3.ClampMagnitude(horiz, config.softSpeedCap);
            _velocity.x = horiz.x;
            _velocity.z = horiz.z;
        }

        private void TryConsumeJump()
        {
            if (_jumpBufferTimer <= 0f)
                return;

            float baseJumpVel = Mathf.Sqrt(2f * config.gravityUp * config.jumpHeight);

            if (isWallRunning)
            {
                Vector3 horiz = new Vector3(_velocity.x, 0f, _velocity.z) * config.wallJumpForwardBoost;
                horiz += _wallNormal * config.wallJumpNormalForce;
                horiz = Vector3.ClampMagnitude(horiz, config.softSpeedCap);
                _velocity = new Vector3(horiz.x, config.wallJumpUpForce, horiz.z);
                isWallRunning = false;
                _wallRunSide = 0;
                _wallRegrabTimer = config.wallRegrabCooldown;
                _jumpBufferTimer = 0f;
                return;
            }

            if (_coyoteTimer > 0f)
            {
                // Coil-Hop: libera el resorte acumulado con >100% de momento.
                if (isSliding && coilTension >= config.coilSweetSpotThreshold)
                {
                    Vector3 flatDir = new Vector3(_velocity.x, 0f, _velocity.z);
                    if (flatDir.sqrMagnitude < 0.01f) flatDir = transform.forward;
                    flatDir.Normalize();

                    float launchSpeed = Mathf.Clamp(
                        Mathf.Max(HorizontalSpeed * config.coilHopMomentumMultiplier, config.coilHopMinLaunchSpeed),
                        config.coilHopMinLaunchSpeed,
                        config.softSpeedCap);

                    _velocity.x = flatDir.x * launchSpeed;
                    _velocity.z = flatDir.z * launchSpeed;
                    GameEvents.RaiseOverwindTriggered(2.0f, "Coil-Hop");
                }

                _velocity.y = baseJumpVel;
                isGrounded = false;
                isSliding = false;
                coilTension = 0f;
                SetCapsuleHeight(config.standingHeight);
                _coyoteTimer = 0f;
                _jumpBufferTimer = 0f;
                return;
            }

            if (_airJumpsRemaining > 0)
            {
                _velocity.y = baseJumpVel * 0.96f;
                _airJumpsRemaining--;
                _jumpBufferTimer = 0f;
            }
        }

        private void ApplyGravity()
        {
            if (isGrounded) return;

            float g = _velocity.y > 0f ? config.gravityUp : config.gravityDown;
            if (isWallRunning)
                g *= config.wallRunGravityScale;

            _velocity.y -= g * Time.deltaTime;
        }

        private void SetCapsuleHeight(float height)
        {
            _controller.height = height;
            _controller.center = Vector3.up * (height * 0.5f);
        }

        private bool CanUseWallSkim() => progression == null || progression.HasAbility(AbilityId.WallSkim);

        /// <summary>Inyecta un impulso instantáneo (ej. Bramador recoil, Resonance Slam o Pendulum Slingshot).</summary>
        public void AddImpulse(Vector3 impulse, bool clampHorizontal = true)
        {
            _velocity += impulse;
            if (clampHorizontal)
            {
                Vector3 horiz = Vector3.ClampMagnitude(new Vector3(_velocity.x, 0f, _velocity.z), config.softSpeedCap);
                _velocity.x = horiz.x;
                _velocity.z = horiz.z;
            }
            if (impulse.y > 2f)
                isGrounded = false;
        }

        /// <summary>Sustituye la velocidad directamente (usado por Pendulum Tether).</summary>
        public void SetVelocity(Vector3 newVelocity)
        {
            _velocity = newVelocity;
        }

        /// <summary>Teletransporta de forma segura desactivando temporalmente el CharacterController (Rewind Blink).</summary>
        public void ApplyRewindState(Vector3 targetPosition, Vector3 targetVelocity)
        {
            _controller.enabled = false;
            transform.position = targetPosition;
            _controller.enabled = true;
            _velocity = targetVelocity;
        }

        public void SetExternalControl(bool active)
        {
            _externalControlActive = active;
        }
    }
}
