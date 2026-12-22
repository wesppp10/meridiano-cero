using MeridianoCero.Core;
using UnityEngine;

namespace MeridianoCero.Data
{
    [CreateAssetMenu(menuName = "Meridiano Cero/Data/Ability Data", fileName = "SO_Ability_New")]
    public class AbilityDataSO : ScriptableObject
    {
        public AbilityId abilityId;
        public string displayName;
        [TextArea(2, 4)] public string description;
        public float cooldownSeconds = 7.0f;
        public float activeDurationSeconds = 3.0f;
        public float radiusMeters = 6.0f;
        public int unlockAct = 1;
    }
}
