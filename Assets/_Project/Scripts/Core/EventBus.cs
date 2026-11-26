using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    public static class EventBus
    {
        public static event Action<EnemyBase> OnEnemyDied;
        public static event Action<int> OnLevelUp;
        public static event Action<EvolutionSO> OnEvolved;
        public static event Action<EnemySO> OnBossDefeated;
        public static event Action<float> OnEssenceCollected;
        public static void RaiseEnemyDied(EnemyBase e) => OnEnemyDied?.Invoke(e);
        public static void RaiseLevelUp(int level) => OnLevelUp?.Invoke(level);
        public static void RaiseEvolved(EvolutionSO stage) => OnEvolved?.Invoke(stage);
        public static void RaiseBossDefeated(EnemySO boss) => OnBossDefeated?.Invoke(boss);
        public static void RaiseEssenceCollected(float amount) => OnEssenceCollected?.Invoke(amount);
    }
}
