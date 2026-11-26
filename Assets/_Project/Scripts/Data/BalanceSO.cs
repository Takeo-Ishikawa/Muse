using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    [CreateAssetMenu(fileName = "BalanceSO", menuName = "Goblin/BalanceSO")]
    public class BalanceSO : ScriptableObject
    {
        [Header("Essencia por nivel: 20 x 1.35^(nivel-1)  (GDD §3)")]
        public int essenceBase = 20;
        public float essenceGrowth = 1.35f;
        [Header("Ondas (GDD §3)")]
        public float waveHpScale = 0.12f;
        public int waveExtraEnemyPerWave = 1;
        public int maxEnemiesOnScreen = 40;
        public int bossEveryWaves = 5;
        [Header("Offline (GDD §6)")]
        public float offlineRate = 0.5f;
        public float offlineCapHours = 4f;
        [Header("Ossos")]
        public float boneDropChanceOgre = 0.2f;
        public static int EssenceForLevel(int level, int essenceBase, float essenceGrowth)
        {
            if (level < 1) level = 1;
            return Mathf.RoundToInt(essenceBase * Mathf.Pow(essenceGrowth, level - 1));
        }
        public int EssenceForLevel(int level) => EssenceForLevel(level, essenceBase, essenceGrowth);
    }
}
