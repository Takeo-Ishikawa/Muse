using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    [CreateAssetMenu(fileName = "PlayerStatsSO", menuName = "Goblin/PlayerStatsSO")]
    public class PlayerStatsSO : ScriptableObject
    {
        [Header("Base - Nivel 1 (GDD §3)")]
        public float maxHpBase = 30f;
        public float hpPerLevel = 6f;
        public float damageBase = 6f;
        public float damagePerLevel = 1.5f;
        public float attackRateBase = 1.2f;
        public float attackRateMax = 2.5f;
        public float huntRadiusBase = 2.2f;
        public float huntRadiusPerEvolution = 0.15f;
        public float moveSpeedBase = 3.4f;
    }
}
