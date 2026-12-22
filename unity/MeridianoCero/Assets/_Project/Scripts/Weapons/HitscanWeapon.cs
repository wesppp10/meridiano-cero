using MeridianoCero.Core;
using UnityEngine;

namespace MeridianoCero.Weapons
{
    /// <summary>
    /// Implementación hitscan rápida para el vertical slice (sirve de base jugable para
    /// Punzó-I, Bramador y Aguja-VII antes de especializar cada subclase con Claude).
    /// </summary>
    public class HitscanWeapon : WeaponBase
    {
        [SerializeField] private float bramadorRecoilImpulse = 13.5f;

        protected override void FirePrimaryImpl()
        {
            if (aimCamera == null || data == null) return;

            int pellets = Mathf.Max(1, data.pelletsPerShot);
            float damagePerPellet = data.baseDamage / pellets;
            if (IsOverwindActive)
                damagePerPellet *= data.overwindDamageMultiplier;

            for (int i = 0; i < pellets; i++)
            {
                Vector3 dir = ApplySpread(aimCamera.transform.forward, data.spreadDegrees);
                if (Physics.Raycast(aimCamera.transform.position, dir, out RaycastHit hit, data.range, hitMask, QueryTriggerInteraction.Ignore))
                {
                    bool isWeakSpot = hit.collider.gameObject.layer == 11; // EnemyWeakSpot
                    float finalDamage = isWeakSpot ? damagePerPellet * data.weakSpotMultiplier : damagePerPellet;

                    IDamageable target = hit.collider.GetComponentInParent<IDamageable>();
                    if (target != null && target.IsAlive)
                    {
                        target.ApplyDamage(new DamageInfo(
                            finalDamage,
                            hit.point,
                            hit.normal,
                            gameObject,
                            isWeakSpot,
                            IsOverwindActive));

                        bool airborne = motor != null && !motor.IsGrounded;
                        cadence?.RegisterStyleEvent(isWeakSpot ? 35f : 15f, data.weaponId, airborne);
                    }
                }
            }
        }

        public override void TryAltFire()
        {
            if (data == null || motor == null || aimCamera == null) return;

            // Demo jugable de la Descarga de Retroceso de Bramador (rocket-jump cinético).
            if (data.weaponId == WeaponId.Bramador)
            {
                Vector3 recoilDir = -aimCamera.transform.forward;
                motor.AddImpulse(recoilDir * bramadorRecoilImpulse + Vector3.up * 2.5f);
                if (lookCamera != null)
                {
                    lookCamera.AddRecoil(5.5f, 1.0f);
                    lookCamera.AddFovKick(7f);
                }
                cadence?.RegisterStyleEvent(25f, data.weaponId, !motor.IsGrounded, isCombo: true);
            }
        }

        private static Vector3 ApplySpread(Vector3 forward, float spreadDegrees)
        {
            if (spreadDegrees <= 0.001f) return forward;
            Vector2 rnd = Random.insideUnitCircle * Mathf.Tan(spreadDegrees * Mathf.Deg2Rad);
            Quaternion basis = Quaternion.LookRotation(forward);
            return (forward + basis * new Vector3(rnd.x, rnd.y, 0f)).normalized;
        }
    }
}
