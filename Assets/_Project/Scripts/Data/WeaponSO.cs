using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    [CreateAssetMenu(fileName = "WeaponSO", menuName = "Goblin/WeaponSO")]
    public class WeaponSO : ScriptableObject
    {
        public string weaponName = "Garra";
        public float damage = 6f;
        public float attackRate = 1.2f;
        public float range = 2.2f;
        public bool isArc;
        public int maxTargets = 1;
        public bool isProjectile;
        public float projectileSpeed = 8f;
        public string description;
    }
}
