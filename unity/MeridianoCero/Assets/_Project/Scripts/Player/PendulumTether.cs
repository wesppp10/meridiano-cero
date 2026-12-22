using MeridianoCero.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MeridianoCero.Player
{
    /// <summary>
    /// Gancho de Péndulo angular: a diferencia de un grapple lineal, mantiene la distancia de cuerda
    /// y conserva la componente tangencial de velocidad para hacer slingshots reales.
    /// </summary>
    public class PendulumTether : MonoBehaviour
    {
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private Transform aimCamera;
        [SerializeField] private ProgressionState progression;
        [SerializeField] private LayerMask nodeMask;
        [SerializeField] private LineRenderer tetherLine;

        [Header("Tuning")]
        [SerializeField] private float maxRange = 26f;
        [SerializeField] private float aimAssistRadius = 1.6f;
        [SerializeField] private float pullForce = 18f;
        [SerializeField] private float slingshotBoost = 1.20f;
        [SerializeField] private float cooldownSeconds = 2.5f;

        private bool _isAttached;
        private Vector3 _anchorPoint;
        private float _ropeLength;
        private float _cooldownTimer;

        private void Update()
        {
            _cooldownTimer = Mathf.Max(0f, _cooldownTimer - Time.deltaTime);

            bool unlocked = progression == null || progression.HasAbility(AbilityId.PendulumTether);
            Keyboard kb = Keyboard.current;
            if (!unlocked || kb == null || motor == null || aimCamera == null)
                return;

            if (kb.eKey.wasPressedThisFrame)
            {
                if (_isAttached)
                    ReleaseTether(applySlingshot: true);
                else if (_cooldownTimer <= 0f)
                    TryAttach();
            }

            if (_isAttached && kb.eKey.wasReleasedThisFrame)
                ReleaseTether(applySlingshot: true);

            if (_isAttached)
            {
                SimulateSwing();
                UpdateLineVisual(true);
            }
            else
            {
                UpdateLineVisual(false);
            }
        }

        private void TryAttach()
        {
            if (Physics.SphereCast(
                    aimCamera.position,
                    aimAssistRadius,
                    aimCamera.forward,
                    out RaycastHit hit,
                    maxRange,
                    nodeMask,
                    QueryTriggerInteraction.Collide))
            {
                _anchorPoint = hit.collider.bounds.center;
                _ropeLength = Mathf.Max(3.5f, Vector3.Distance(transform.position, _anchorPoint));
                _isAttached = true;
            }
        }

        private void SimulateSwing()
        {
            Vector3 toAnchor = _anchorPoint - transform.position;
            float dist = toAnchor.magnitude;
            if (dist < 2.2f)
            {
                ReleaseTether(applySlingshot: true);
                return;
            }

            Vector3 dir = toAnchor / dist;
            Vector3 v = motor.Velocity;

            // Empuje suave hacia el nodo + conservación tangencial estricta.
            v += dir * (pullForce * Time.deltaTime);

            if (dist > _ropeLength)
            {
                float radialOut = Vector3.Dot(v, -dir);
                if (radialOut > 0f)
                    v += dir * radialOut;
            }
            else
            {
                _ropeLength = Mathf.Lerp(_ropeLength, dist, 2.2f * Time.deltaTime);
            }

            motor.SetVelocity(Vector3.ClampMagnitude(v, motor.Config.softSpeedCap));
        }

        private void ReleaseTether(bool applySlingshot)
        {
            if (!_isAttached) return;
            _isAttached = false;
            _cooldownTimer = cooldownSeconds;

            if (applySlingshot)
            {
                Vector3 boosted = motor.Velocity * slingshotBoost + Vector3.up * 3.8f;
                motor.SetVelocity(Vector3.ClampMagnitude(boosted, motor.Config.softSpeedCap));
            }
        }

        private void UpdateLineVisual(bool visible)
        {
            if (tetherLine == null) return;
            tetherLine.enabled = visible;
            if (visible)
            {
                tetherLine.SetPosition(0, transform.position + Vector3.up * 1.1f);
                tetherLine.SetPosition(1, _anchorPoint);
            }
        }
    }
}
