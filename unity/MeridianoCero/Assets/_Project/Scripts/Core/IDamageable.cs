using UnityEngine;

namespace MeridianoCero.Core
{
    public struct DamageInfo
    {
        public float Amount;
        public Vector3 HitPoint;
        public Vector3 HitNormal;
        public bool IsWeakSpot;
        public bool IsOverwind;
        public bool IsFromRewindEcho;
        public GameObject Instigator;

        public DamageInfo(
            float amount,
            Vector3 hitPoint,
            Vector3 hitNormal,
            GameObject instigator,
            bool isWeakSpot = false,
            bool isOverwind = false,
            bool isFromRewindEcho = false)
        {
            Amount = amount;
            HitPoint = hitPoint;
            HitNormal = hitNormal;
            Instigator = instigator;
            IsWeakSpot = isWeakSpot;
            IsOverwind = isOverwind;
            IsFromRewindEcho = isFromRewindEcho;
        }
    }

    public interface IDamageable
    {
        bool IsAlive { get; }
        void ApplyDamage(in DamageInfo info);
    }
}
