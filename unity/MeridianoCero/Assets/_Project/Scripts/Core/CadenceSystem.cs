using UnityEngine;

namespace MeridianoCero.Core
{
    /// <summary>
    /// Sistema "El Compás": mide el ritmo cinético del jugador (F → C → B → A → S → Ω).
    /// Premia variedad de armas, bajas aéreas, combos cruzados y recargas en el tic de Sobrecuerda.
    /// </summary>
    public class CadenceSystem : MonoBehaviour
    {
        [Header("Score Thresholds")]
        [SerializeField] private float[] rankThresholds = { 0f, 120f, 280f, 500f, 780f, 1100f };
        [SerializeField] private float maxScore = 1350f;
        [SerializeField] private float decayPerSecond = 28f;
        [SerializeField] private float damagedPenalty = 180f;

        [Header("Omega Surge Charge")]
        [SerializeField] private float omegaCharge;
        [SerializeField] private float omegaMaxCharge = 100f;

        public float CurrentScore { get; private set; }
        public CadenceRank CurrentRank { get; private set; } = CadenceRank.F;
        public float OmegaNormalized => Mathf.Clamp01(omegaCharge / omegaMaxCharge);

        private WeaponId _lastWeaponUsed;
        private int _sameWeaponStreak;

        private void Update()
        {
            if (CurrentScore <= 0f)
                return;

            float rankDecayMultiplier = 1f + (int)CurrentRank * 0.25f;
            CurrentScore = Mathf.Max(0f, CurrentScore - decayPerSecond * rankDecayMultiplier * Time.deltaTime);
            RecalculateRankAndNotify();
        }

        public void RegisterStyleEvent(float basePoints, WeaponId weapon, bool airborne = false, bool isCombo = false)
        {
            float varietyMultiplier = 1f;
            if (!isCombo && weapon == _lastWeaponUsed)
            {
                _sameWeaponStreak++;
                varietyMultiplier = Mathf.Max(0.45f, 1f - _sameWeaponStreak * 0.15f);
            }
            else
            {
                _lastWeaponUsed = weapon;
                _sameWeaponStreak = 0;
                varietyMultiplier = 1.15f;
            }

            float aerialMultiplier = airborne ? 1.35f : 1f;
            float delta = basePoints * varietyMultiplier * aerialMultiplier;

            CurrentScore = Mathf.Clamp(CurrentScore + delta, 0f, maxScore);
            omegaCharge = Mathf.Clamp(omegaCharge + delta * 0.08f, 0f, omegaMaxCharge);

            RecalculateRankAndNotify();
        }

        public void RegisterPlayerDamaged()
        {
            CurrentScore = Mathf.Max(0f, CurrentScore - damagedPenalty);
            RecalculateRankAndNotify();
        }

        public bool TryConsumeOmegaSurge()
        {
            if (omegaCharge < omegaMaxCharge)
                return false;

            omegaCharge = 0f;
            return true;
        }

        private void RecalculateRankAndNotify()
        {
            CadenceRank rank = CadenceRank.F;
            for (int i = rankThresholds.Length - 1; i >= 0; i--)
            {
                if (CurrentScore >= rankThresholds[i])
                {
                    rank = (CadenceRank)i;
                    break;
                }
            }

            CurrentRank = rank;
            GameEvents.RaiseCadenceChanged(CurrentRank, Mathf.Clamp01(CurrentScore / maxScore));
        }
    }
}
