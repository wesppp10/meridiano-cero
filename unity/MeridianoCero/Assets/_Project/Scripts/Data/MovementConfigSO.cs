using UnityEngine;

namespace MeridianoCero.Data
{
    [CreateAssetMenu(menuName = "Meridiano Cero/Config/Movement Config", fileName = "SO_Movement_Default")]
    public class MovementConfigSO : ScriptableObject
    {
        [Header("Capsule Metrics (meters)")]
        public float standingHeight = 1.85f;
        public float slideHeight = 0.95f;
        public float capsuleRadius = 0.40f;

        [Header("Speeds (m/s)")]
        public float baseMoveSpeed = 8.5f;
        public float sprintSpeed = 11.5f;
        public float softSpeedCap = 28.0f;
        public float minSlideSpeed = 6.0f;
        public float coilHopMinLaunchSpeed = 16.5f;
        public float coilHopMomentumMultiplier = 1.12f;

        [Header("Acceleration & Friction")]
        public float groundAcceleration = 65.0f;
        public float airAcceleration = 18.0f;
        public float groundFriction = 10.0f;
        public float slideFriction = 0.45f;
        public float slopeSlideAcceleration = 26.0f;

        [Header("Jumping & Gravity")]
        public float jumpHeight = 2.4f;
        public float gravityUp = 24.0f;
        public float gravityDown = 32.0f;
        public float coyoteTime = 0.14f;
        public float jumpBufferTime = 0.15f;
        public int maxAirJumps = 1;

        [Header("Coil-Slide Tension")]
        public float coilChargeRate = 1.33f;       // ~0.75 s en plano
        public float coilSlopeBonusMultiplier = 2.0f;
        public float coilSweetSpotThreshold = 0.65f;

        [Header("Wall-Skim (Latón)")]
        public float wallCheckDistance = 0.85f;
        public float wallRunGravityScale = 0.25f;
        public float wallRunSpeedBoost = 1.10f;
        public float wallJumpNormalForce = 10.5f;
        public float wallJumpUpForce = 9.8f;
        public float wallJumpForwardBoost = 1.08f;
        public float wallRegrabCooldown = 0.22f;

        [Header("Camera Feel")]
        public float baseFov = 85f;
        public float sprintFov = 94f;
        public float maxKineticFov = 108f;
        public float wallRunTiltDegrees = 11f;
        public float fovLerpSpeed = 8f;
    }
}
