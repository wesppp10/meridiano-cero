using MeridianoCero.Core;
using UnityEngine;

namespace MeridianoCero.Data
{
    [CreateAssetMenu(menuName = "Meridiano Cero/Data/Weapon Data", fileName = "SO_Weapon_New")]
    public class WeaponDataSO : ScriptableObject
    {
        public WeaponId weaponId;
        public string displayName;
        [TextArea(2, 4)] public string description;

        [Header("Primary Fire")]
        public float baseDamage = 22f;
        public float fireRate = 4.5f;           // disparos / seg
        public int magazineSize = 8;
        public float range = 120f;
        public float weakSpotMultiplier = 2.0f;
        public bool isAutomatic = false;
        public int pelletsPerShot = 1;
        public float spreadDegrees = 0.6f;

        [Header("Reload & Sobrecuerda")]
        public float reloadDuration = 1.25f;
        [Range(0.1f, 0.9f)] public float overwindWindowStart01 = 0.55f;
        [Range(0.1f, 0.95f)] public float overwindWindowEnd01 = 0.72f;
        public float overwindDamageMultiplier = 1.25f;
        public float overwindJamPenalty = 0.25f;

        [Header("Camera Recoil")]
        public float recoilPitch = 2.2f;
        public float recoilYawJitter = 0.5f;
        public float hitstopDuration = 0.03f;

        [Header("Unlock Info")]
        public int unlockAct = 0;
        public string altFireName;
        [TextArea(2, 3)] public string altFireDescription;
    }
}
