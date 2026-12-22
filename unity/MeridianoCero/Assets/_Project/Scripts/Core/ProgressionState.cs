using System.Collections.Generic;
using UnityEngine;

namespace MeridianoCero.Core
{
    /// <summary>
    /// Estado progresivo de la campaña: el jugador inicia solo con Punzó-I y sin habilidades,
    /// y va desbloqueando armas, verbos horológicos, Piñones de Oro y Cintas de Bronce.
    /// </summary>
    public class ProgressionState : MonoBehaviour
    {
        [Header("Debug / Sandbox Preset")]
        [SerializeField] private bool unlockAllForTesting = false;

        [Header("Campaign Counters")]
        [SerializeField] private int currentAct = 0;
        [SerializeField] private int goldPinions = 0;

        private readonly HashSet<AbilityId> _unlockedAbilities = new HashSet<AbilityId>();
        private readonly HashSet<WeaponId> _unlockedWeapons = new HashSet<WeaponId>();
        private readonly HashSet<int> _collectedTapes = new HashSet<int>();
        private readonly Dictionary<WeaponId, int> _weaponTiers = new Dictionary<WeaponId, int>();

        public int CurrentAct => currentAct;
        public int GoldPinions => goldPinions;

        private void Awake()
        {
            // Estado inicial del Prólogo: únicamente Punzó-I.
            _unlockedWeapons.Add(WeaponId.PunzoI);

            if (unlockAllForTesting)
            {
                foreach (AbilityId ability in System.Enum.GetValues(typeof(AbilityId)))
                    _unlockedAbilities.Add(ability);
                foreach (WeaponId weapon in System.Enum.GetValues(typeof(WeaponId)))
                    _unlockedWeapons.Add(weapon);
            }
        }

        public bool HasAbility(AbilityId ability) => _unlockedAbilities.Contains(ability);
        public bool HasWeapon(WeaponId weapon) => _unlockedWeapons.Contains(weapon);
        public int GetWeaponTier(WeaponId weapon) => _weaponTiers.TryGetValue(weapon, out int tier) ? tier : 0;

        public void UnlockAbility(AbilityId ability)
        {
            if (_unlockedAbilities.Add(ability))
                GameEvents.RaiseAbilityUnlocked(ability);
        }

        public void UnlockWeapon(WeaponId weapon)
        {
            if (_unlockedWeapons.Add(weapon))
                GameEvents.RaiseWeaponUnlocked(weapon);
        }

        public void AddGoldPinions(int amount)
        {
            if (amount <= 0) return;
            goldPinions += amount;
            GameEvents.RaiseGoldPinionsChanged(goldPinions);
        }

        public bool TryUpgradeWeapon(WeaponId weapon)
        {
            int currentTier = GetWeaponTier(weapon);
            if (!_unlockedWeapons.Contains(weapon) || currentTier >= 3)
                return false;

            int cost = currentTier + 1; // Tier 1 = 1, Tier 2 = 2, Tier 3 = 3 Piñones
            if (goldPinions < cost)
                return false;

            goldPinions -= cost;
            _weaponTiers[weapon] = currentTier + 1;
            GameEvents.RaiseGoldPinionsChanged(goldPinions);
            return true;
        }

        public void CollectBronzeTape(int tapeIndex)
        {
            if (_collectedTapes.Add(tapeIndex))
                GameEvents.RaiseBronzeTapeCollected(tapeIndex);
        }

        public void SetAct(int act)
        {
            currentAct = Mathf.Clamp(act, 0, 4);
        }
    }
}
