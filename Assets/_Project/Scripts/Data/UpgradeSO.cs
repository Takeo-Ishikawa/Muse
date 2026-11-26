using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    public enum UpgradeRarity { Common, Rare, Epic }
    [CreateAssetMenu(fileName = "UpgradeSO", menuName = "Goblin/UpgradeSO")]
    public class UpgradeSO : ScriptableObject
    {
        public string upgradeId;
        public string displayName;
        public string description;
        public UpgradeRarity rarity = UpgradeRarity.Common;
        public float damagePct;
        public float speedPct;
        public float radiusPct;
        public float maxHpFlat;
        public float attackSpeedPct;
        public float essencePct;
        public float extraHitChance;
        public float healOnEvolvePct;
    }
}
