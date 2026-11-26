using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    public class LevelUpSystem : MonoBehaviour
    {
        [SerializeField] BalanceSO balance;
        [SerializeField] PlayerStats playerStats;
        [SerializeField] UpgradeSystem upgradeSystem;
        [SerializeField] UpgradePicker upgradePicker;
        public static int EssenceForLevel(int level, BalanceSO b) => b != null ? b.EssenceForLevel(level) : BalanceSO.EssenceForLevel(level, 20, 1.35f);
        void OnEnable() => EventBus.OnLevelUp += OnLevelUp;
        void OnDisable() => EventBus.OnLevelUp -= OnLevelUp;
        void OnLevelUp(int level)
        {
            if (GameManager.Instance != null) SaveSystem.Save(GameManager.Instance.Save);
            var choices = upgradeSystem != null ? upgradeSystem.PickThree() : new UpgradeSO[0];
            if (upgradePicker != null && choices.Length == 3) upgradePicker.Show(choices);
        }
    }
}
