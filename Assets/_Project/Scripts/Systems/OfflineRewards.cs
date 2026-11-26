using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    public static class OfflineRewards
    {
        public static float CalculateOfflineEssence(SaveData save, BalanceSO balance)
        {
            if (save == null || balance == null) return 0f;
            if (save.offlineRewardClaimed) return 0f;
            var away = SaveSystem.AwayTime(save);
            double cappedHours = System.Math.Min(away.TotalHours, balance.offlineCapHours);
            if (cappedHours <= 0) return 0f;
            return (float)(save.essencePerMinute * balance.offlineRate * cappedHours * 60.0);
        }
        public static float ClaimOfflineEssence(SaveData save, BalanceSO balance)
        {
            float amount = CalculateOfflineEssence(save, balance);
            if (amount <= 0f) return 0f;
            save.essence += amount;
            save.offlineRewardClaimed = true;
            SaveSystem.Save(save);
            return amount;
        }
    }
}
