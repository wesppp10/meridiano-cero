using MeridianoCero.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MeridianoCero.Player
{
    /// <summary>
    /// Giro de Muelle (Rewind Blink): almacena 2.0 s de posición y velocidad en un ring buffer
    /// sin alocaciones de GC. Al pulsar Q rebobinas conservando munición, rango y daño infligido,
    /// e inviertes proyectiles enemigos (IRewindable) que crucen el Eco de Cuarzo.
    /// </summary>
    public class RewindBlink : MonoBehaviour
    {
        private struct Snapshot
        {
            public Vector3 Position;
            public Vector3 Velocity;
        }

        [SerializeField] private PlayerMotor motor;
        [SerializeField] private PlayerLookCamera lookCamera;
        [SerializeField] private ProgressionState progression;
        [SerializeField] private LayerMask enemyProjectileMask;

        [Header("Tuning")]
        [SerializeField] private float historyDuration = 2.0f;
        [SerializeField] private float sampleInterval = 0.05f;
        [SerializeField] private float rewindDuration = 0.22f;
        [SerializeField] private float cooldownSeconds = 7.0f;
        [SerializeField] private float echoDeflectRadius = 2.5f;

        private Snapshot[] _buffer;
        private int _writeIndex;
        private int _count;
        private float _sampleTimer;
        private float _cooldownTimer;

        private bool _isRewinding;
        private float _rewindTimer;
        private Vector3 _rewindStartPos;
        private Vector3 _rewindTargetPos;
        private Vector3 _rewindExitVel;

        private readonly Collider[] _deflectHits = new Collider[16];

        private void Awake()
        {
            int capacity = Mathf.Max(8, Mathf.CeilToInt(historyDuration / sampleInterval));
            _buffer = new Snapshot[capacity];
        }

        private void Update()
        {
            _cooldownTimer = Mathf.Max(0f, _cooldownTimer - Time.deltaTime);

            if (_isRewinding)
            {
                StepRewind();
                return;
            }

            _sampleTimer += Time.deltaTime;
            if (_sampleTimer >= sampleInterval && motor != null)
            {
                _sampleTimer -= sampleInterval;
                RecordSnapshot();
            }

            bool unlocked = progression == null || progression.HasAbility(AbilityId.RewindBlink);
            if (unlocked && _cooldownTimer <= 0f && _count > 2 && Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
            {
                BeginRewind();
            }
        }

        private void RecordSnapshot()
        {
            _buffer[_writeIndex] = new Snapshot
            {
                Position = transform.position,
                Velocity = motor.Velocity
            };
            _writeIndex = (_writeIndex + 1) % _buffer.Length;
            _count = Mathf.Min(_count + 1, _buffer.Length);
        }

        private void BeginRewind()
        {
            int oldestIndex = (_writeIndex - _count + _buffer.Length) % _buffer.Length;
            Snapshot target = _buffer[oldestIndex];

            _rewindStartPos = transform.position;
            _rewindTargetPos = target.Position;
            // Conserva la mayor velocidad entre la de entrada y la guardada para uso agresivo.
            _rewindExitVel = motor.Velocity.sqrMagnitude > target.Velocity.sqrMagnitude
                ? motor.Velocity
                : target.Velocity;

            _isRewinding = true;
            _rewindTimer = 0f;
            _cooldownTimer = cooldownSeconds;
            motor.SetExternalControl(true);
            if (lookCamera != null)
                lookCamera.AddFovKick(-10f);

            DeflectProjectilesAround(_rewindStartPos);
        }

        private void StepRewind()
        {
            _rewindTimer += Time.deltaTime;
            float t = Mathf.Clamp01(_rewindTimer / rewindDuration);
            float eased = 1f - Mathf.Pow(1f - t, 3f);

            Vector3 pos = Vector3.Lerp(_rewindStartPos, _rewindTargetPos, eased);
            motor.ApplyRewindState(pos, Vector3.zero);
            DeflectProjectilesAround(pos);

            if (t >= 1f)
            {
                _isRewinding = false;
                motor.ApplyRewindState(_rewindTargetPos, _rewindExitVel);
                motor.SetExternalControl(false);
                _count = 0;
                _writeIndex = 0;
                if (lookCamera != null)
                    lookCamera.AddFovKick(8f);
            }
        }

        private void DeflectProjectilesAround(Vector3 center)
        {
            int hits = Physics.OverlapSphereNonAlloc(center, echoDeflectRadius, _deflectHits, enemyProjectileMask);
            for (int i = 0; i < hits; i++)
            {
                IRewindable rewindable = _deflectHits[i].GetComponentInParent<IRewindable>();
                rewindable?.OnRewindReverse(center);
            }
        }

        public void ReduceCooldown(float seconds)
        {
            _cooldownTimer = Mathf.Max(0f, _cooldownTimer - seconds);
        }
    }
}
