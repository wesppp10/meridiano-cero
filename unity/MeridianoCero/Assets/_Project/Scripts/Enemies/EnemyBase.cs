using MeridianoCero.Core;
using MeridianoCero.Data;
using UnityEngine;

namespace MeridianoCero.Enemies
{
    /// <summary>
    /// Clase base para enemigos de Meridiano Cero.
    /// Soporta IDamageable e IStasisTarget: durante estasis acumula el daño recibido
    /// y lo libera de golpe multiplicado por 1.5x al reanudarse el tiempo.
    /// </summary>
    public class EnemyBase : MonoBehaviour, IDamageable, IStasisTarget
    {
        [SerializeField] protected EnemyDataSO data;
        [SerializeField] protected float fallbackMaxHealth = 90f;

        public bool IsAlive => _currentHealth > 0f;
        public bool IsInStasis => _stasisTimer > 0f;
        public float CurrentHealth => _currentHealth;
        public float MaxHealth => data != null ? data.maxHealth : fallbackMaxHealth;

        protected float _currentHealth;
        private float _stasisTimer;
        private float _pendingStasisDamage;
        private float _stasisReleaseMultiplier = 1.5f;

        protected virtual void Awake()
        {
            _currentHealth = MaxHealth;
        }

        protected virtual void Update()
        {
            if (_stasisTimer > 0f)
            {
                _stasisTimer -= Time.deltaTime;
                if (_stasisTimer <= 0f)
                    ExitStasis();
            }
        }

        public virtual void ApplyDamage(in DamageInfo info)
        {
            if (!IsAlive) return;

            if (IsInStasis)
            {
                _pendingStasisDamage += info.Amount;
                return;
            }

            DeductHealth(info.Amount, info.IsFromRewindEcho);
        }

        public virtual void EnterStasis(float durationSeconds, float releaseDamageMultiplier)
        {
            if (!IsAlive) return;
            _stasisTimer = Mathf.Max(_stasisTimer, durationSeconds);
            _stasisReleaseMultiplier = Mathf.Max(_stasisReleaseMultiplier, releaseDamageMultiplier);
        }

        public virtual void ExitStasis()
        {
            _stasisTimer = 0f;
            if (_pendingStasisDamage > 0f)
            {
                float burst = _pendingStasisDamage * _stasisReleaseMultiplier;
                _pendingStasisDamage = 0f;
                DeductHealth(burst, isEcho: false);
            }
        }

        protected virtual void DeductHealth(float amount, bool isEcho)
        {
            _currentHealth = Mathf.Max(0f, _currentHealth - amount);
            if (_currentHealth <= 0f)
                OnDeath();
        }

        protected virtual void OnDeath()
        {
            GameEvents.RaiseEnemyKilled(transform.position, false);
            gameObject.SetActive(false);
        }
    }
}
