using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    public class UpgradeSystem : MonoBehaviour
    {
        [SerializeField] UpgradeSO[] allUpgrades;
        [SerializeField] PlayerStats playerStats;
        public UpgradeSO[] PickThree()
        {
            if (allUpgrades == null || allUpgrades.Length < 3) return new UpgradeSO[0];
            var pool = new List<UpgradeSO>(allUpgrades);
            var picks = new List<UpgradeSO>();
            for (int i = 0; i < 3; i++)
            {
                var pick = RollOne(pool);
                picks.Add(pick);
                pool.Remove(pick);
            }
            return picks.ToArray();
        }
        UpgradeSO RollOne(List<UpgradeSO> pool)
        {
            float roll = UnityEngine.Random.value;
            UpgradeRarity wanted = roll < 0.70f ? UpgradeRarity.Common : roll < 0.95f ? UpgradeRarity.Rare : UpgradeRarity.Epic;
            var ofRarity = pool.FindAll(u => u.rarity == wanted);
            var source = ofRarity.Count > 0 ? ofRarity : pool;
            return source[UnityEngine.Random.Range(0, source.Count)];
        }
        public void Apply(UpgradeSO upgrade)
        {
            if (upgrade == null) return;
            playerStats?.ApplyUpgrade(upgrade);
            if (upgrade.healOnEvolvePct > 0f) playerStats?.HealOnEvolve(upgrade.healOnEvolvePct);
        }
    }
}
