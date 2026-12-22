using MeridianoCero.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MeridianoCero.Player
{
    /// <summary>
    /// Eco de Disonancia (Resonance Slam): picado vertical desde el aire que lanza enemigos
    /// cercanos hacia arriba (slow-fall juggle) y activa daño armónico.
    /// </summary>
    public class ResonanceSlam : MonoBehaviour
    {
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private ProgressionState progression;
        [SerializeField] private LayerMask enemyMask;

        [Header("Tuning")]
        [SerializeField] private float minStartHeight = 2.2f;
        [SerializeField] private float slamDownSpeed = -34f;
        [SerializeField] private float baseShockRadius = 6.5f;
        [SerializeField] private float shockDamage = 35f;
        [SerializeField] private float cooldownSeconds = 4.5f;

        private bool _isSlamming;
        private float _cooldownTimer;
        private readonly Collider[] _hits = new Collider[24];

        private void Update()
        {
            _cooldownTimer = Mathf.Max(0f, _cooldownTimer - Time.deltaTime);
            if (motor == null) return;

            bool unlocked = progression == null || progression.HasAbility(AbilityId.ResonanceSlam);
            if (_isSlamming)
            {
                if (motor.IsGrounded)
                {
                    _isSlamming = false;
                    TriggerShockwave();
                }
                return;
            }

            bool slamPressed = Keyboard.current != null && Keyboard.current.leftCtrlKey.wasPressedThisFrame;
            if (unlocked && _cooldownTimer <= 0f && !motor.IsGrounded && slamPressed)
            {
                if (!Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, minStartHeight, ~(1 << 6), QueryTriggerInteraction.Ignore))
                {
                    _isSlamming = true;
                    motor.SetVelocity(new Vector3(0f, slamDownSpeed, 0f));
                }
            }
        }

        private void TriggerShockwave()
        {
            _cooldownTimer = cooldownSeconds;
            int count = Physics.OverlapSphereNonAlloc(transform.position, baseShockRadius, _hits, enemyMask);
            for (int i = 0; i < count; i++)
            {
                IDamageable dmg = _hits[i].GetComponentInParent<IDamageable>();
                if (dmg != null && dmg.IsAlive)
                {
                    dmg.ApplyDamage(new DamageInfo(shockDamage, _hits[i].bounds.center, Vector3.up, gameObject));
                }

                Rigidbody rb = _hits[i].GetComponentInParent<Rigidbody>();
                if (rb != null && !rb.isKinematic)
                    rb.AddForce(Vector3.up * 11f, ForceMode.VelocityChange);
            }
            GameEvents.RaiseOverwindTriggered(2.5f, "Eco de Disonancia");
        }
    }
}
