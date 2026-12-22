using UnityEngine;

namespace MeridianoCero.Data
{
    [CreateAssetMenu(menuName = "Meridiano Cero/Data/Enemy Data", fileName = "SO_Enemy_New")]
    public class EnemyDataSO : ScriptableObject
    {
        public string displayName;
        public float maxHealth = 90f;
        public float moveSpeed = 5.0f;
        public float attackRange = 22f;
        public float telegraphDuration = 0.55f;
        public float baseDamage = 14f;
        public float stylePointsOnKill = 60f;
        public int amberShardsDropped = 2;
        public bool isBoss = false;
    }
}
