using MeridianoCero.Core;
using UnityEngine;

namespace MeridianoCero.Enemies
{
    /// <summary>
    /// Base multifase para los 4 jefes (Vael, Áurea/Azogue, Memoria-04 y Cronócrata Solaris).
    /// Publica cambios de vida y fase mediante GameEvents sin acoplarse a la UI.
    /// </summary>
    public abstract class BossBase : EnemyBase
    {
        [Header("Boss Phases (0..1 thresholds descending, e.g. 0.55 para 2 fases)")]
        [SerializeField] protected string bossDisplayTitle = "EL CARCELERO DE ENGRANES";
        [SerializeField] protected float[] phaseThresholds = { 0.55f };

        public int CurrentPhaseIndex { get; private set; } = 0;

        public virtual void BeginEncounter()
        {
            _currentHealth = MaxHealth;
            CurrentPhaseIndex = 0;
            GameEvents.RaiseBossEncounterActive(true);
            GameEvents.RaiseBossHealthChanged(_currentHealth, MaxHealth, bossDisplayTitle);
        }

        protected override void DeductHealth(float amount, bool isEcho)
        {
            base.DeductHealth(amount, isEcho);
            GameEvents.RaiseBossHealthChanged(_currentHealth, MaxHealth, bossDisplayTitle);

            float hpRatio = _currentHealth / Mathf.Max(1f, MaxHealth);
            if (CurrentPhaseIndex < phaseThresholds.Length && hpRatio <= phaseThresholds[CurrentPhaseIndex])
            {
                CurrentPhaseIndex++;
                OnPhaseTransition(CurrentPhaseIndex);
            }
        }

        protected abstract void OnPhaseTransition(int newPhaseIndex);

        protected override void OnDeath()
        {
            GameEvents.RaiseBossEncounterActive(false);
            base.OnDeath();
        }
    }
}
