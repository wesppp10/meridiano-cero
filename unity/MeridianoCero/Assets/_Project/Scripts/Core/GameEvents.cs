using System;
using UnityEngine;

namespace MeridianoCero.Core
{
    public enum CadenceRank
    {
        F = 0,
        C = 1,
        B = 2,
        A = 3,
        S = 4,
        Omega = 5
    }

    public enum AbilityId
    {
        CoilSlide,
        WallSkim,
        PendulumTether,
        RewindBlink,
        StasisStrike,
        ResonanceSlam,
        AxisZero
    }

    public enum WeaponId
    {
        PunzoI,
        Bramador,
        AgujaVII,
        Diapason,
        CrisolSolar,
        CorazonEscapamiento
    }

    /// <summary>
    /// Bus estático ligero de eventos desacoplados para HUD, audio adaptativo y progresión.
    /// Evita acoplar UI/audio directamente al PlayerMotor o a los bosses.
    /// </summary>
    public static class GameEvents
    {
        public static event Action<CadenceRank, float> OnCadenceChanged;
        public static event Action<float> OnCoilTensionChanged;
        public static event Action<float> OnPlayerSpeedChanged;
        public static event Action<float, string> OnOverwindTriggered;
        public static event Action<AbilityId> OnAbilityUnlocked;
        public static event Action<WeaponId> OnWeaponUnlocked;
        public static event Action<int> OnGoldPinionsChanged;
        public static event Action<int> OnBronzeTapeCollected;
        public static event Action<float, float, string> OnBossHealthChanged;
        public static event Action<bool> OnBossEncounterActive;
        public static event Action<Vector3, bool> OnEnemyKilled;

        public static void RaiseCadenceChanged(CadenceRank rank, float normalizedScore)
            => OnCadenceChanged?.Invoke(rank, normalizedScore);

        public static void RaiseCoilTensionChanged(float tension01)
            => OnCoilTensionChanged?.Invoke(tension01);

        public static void RaisePlayerSpeedChanged(float speedMetersPerSecond)
            => OnPlayerSpeedChanged?.Invoke(speedMetersPerSecond);

        public static void RaiseOverwindTriggered(float duration, string source)
            => OnOverwindTriggered?.Invoke(duration, source);

        public static void RaiseAbilityUnlocked(AbilityId ability)
            => OnAbilityUnlocked?.Invoke(ability);

        public static void RaiseWeaponUnlocked(WeaponId weapon)
            => OnWeaponUnlocked?.Invoke(weapon);

        public static void RaiseGoldPinionsChanged(int total)
            => OnGoldPinionsChanged?.Invoke(total);

        public static void RaiseBronzeTapeCollected(int tapeIndex)
            => OnBronzeTapeCollected?.Invoke(tapeIndex);

        public static void RaiseBossHealthChanged(float current, float max, string bossTitle)
            => OnBossHealthChanged?.Invoke(current, max, bossTitle);

        public static void RaiseBossEncounterActive(bool active)
            => OnBossEncounterActive?.Invoke(active);

        public static void RaiseEnemyKilled(Vector3 worldPos, bool whilePlayerAirborne)
            => OnEnemyKilled?.Invoke(worldPos, whilePlayerAirborne);
    }
}
