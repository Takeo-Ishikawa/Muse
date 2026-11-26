using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    public enum MoveBehaviourType { Straight, Zigzag, KeepDistance, Flee, Stationary }
    [CreateAssetMenu(fileName = "EnemySO", menuName = "Goblin/EnemySO")]
    public class EnemySO : ScriptableObject
    {
        public string enemyName;
        public int maxHp = 10;
        public int damage = 2;
        public int essenceValue = 4;
        public float moveSpeed = 1.2f;
        public MoveBehaviourType behaviour = MoveBehaviourType.Straight;
        public float attackRange = 0.6f;
        public float explosionRadius;
        public bool isBoss;
        public bool frontalShield;
        public float frontalDamageReduction = 0.5f;
        public bool fleesWhenWeak;
        public float fleeHpThreshold = 0.3f;
        public float boneDropChance;
        public string description;
    }
}
