using MeridianoCero.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MeridianoCero.Player
{
    /// <summary>
    /// Parada de Segundo (Stasis Strike): lanza una cúpula de cuarzo cobalto que congela
    /// enemigos y proyectiles durante 3.0 s. El daño recibido detona acumulado x1.5 al finalizar.
    /// </summary>
    public class StasisStrike : MonoBehaviour
    {
        [SerializeField] private Transform aimCamera;
        [SerializeField] private ProgressionState progression;
        [SerializeField] private LayerMask targetMask;

        [Header("Tuning")]
        [SerializeField] private float castRange = 22f;
        [SerializeField] private float stasisRadius = 6.0f;
        [SerializeField] private float stasisDuration = 3.0f;
        [SerializeField] private float releaseDamageMultiplier = 1.5f;
        [SerializeField] private float cooldownSeconds = 9.0f;

        private float _cooldownTimer;
        private readonly Collider[] _overlapBuffer = new Collider[32];

        private void Update()
        {
            _cooldownTimer = Mathf.Max(0f, _cooldownTimer - Time.deltaTime);

            bool unlocked = progression == null || progression.HasAbility(AbilityId.StasisStrike);
            if (!unlocked || _cooldownTimer > 0f || aimCamera == null)
                return;

            if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
                CastStasisPulse();
        }

        private void CastStasisPulse()
        {
            Vector3 center = aimCamera.position + aimCamera.forward * 10f;
            int rayMask = ~(1 << 6); // Excluye la capa Player
            if (Physics.Raycast(aimCamera.position, aimCamera.forward, out RaycastHit hit, castRange, rayMask, QueryTriggerInteraction.Ignore))
                center = hit.point;

            int count = Physics.OverlapSphereNonAlloc(center, stasisRadius, _overlapBuffer, targetMask);
            for (int i = 0; i < count; i++)
            {
                IStasisTarget target = _overlapBuffer[i].GetComponentInParent<IStasisTarget>();
                target?.EnterStasis(stasisDuration, releaseDamageMultiplier);
            }

            _cooldownTimer = cooldownSeconds;
            GameEvents.RaiseOverwindTriggered(stasisDuration, "Parada de Segundo");
        }
    }
}
