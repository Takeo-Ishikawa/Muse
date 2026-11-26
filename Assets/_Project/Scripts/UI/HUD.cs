using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    public class HUD : MonoBehaviour
    {
        [SerializeField] PlayerStats playerStats;
        [SerializeField] Spawner spawner;
        [SerializeField] UnityEngine.UI.Slider hpBar;
        [SerializeField] UnityEngine.UI.Slider essenceBar;
        [SerializeField] TMPro.TextMeshProUGUI levelText;
        [SerializeField] TMPro.TextMeshProUGUI waveText;
        [SerializeField] TMPro.TextMeshProUGUI bossText;
        void Update()
        {
            if (playerStats == null) return;
            if (hpBar != null) hpBar.value = playerStats.MaxHp > 0f ? playerStats.Hp / playerStats.MaxHp : 0f;
            if (essenceBar != null) essenceBar.value = playerStats.EssenceToNextLevel > 0 ? playerStats.Essence / playerStats.EssenceToNextLevel : 0f;
            if (levelText != null) levelText.text = "Nv. " + playerStats.Level;
            if (waveText != null && spawner != null) waveText.text = "Onda " + spawner.Wave;
        }
        public void ShowBoss(string bossName) { if (bossText != null) bossText.text = bossName; }
    }
}
