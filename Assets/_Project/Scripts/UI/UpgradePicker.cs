using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    public class UpgradePicker : MonoBehaviour
    {
        [SerializeField] GameObject panel;
        [SerializeField] UpgradeSystem upgradeSystem;
        UpgradeSO[] currentChoices;
        public void Show(UpgradeSO[] choices)
        {
            currentChoices = choices;
            if (panel != null) panel.SetActive(true);
            Time.timeScale = 0f;
        }
        public void Choose(int index)
        {
            if (currentChoices == null || index < 0 || index >= currentChoices.Length) return;
            upgradeSystem?.Apply(currentChoices[index]);
            if (panel != null) panel.SetActive(false);
            Time.timeScale = 1f;
        }
    }
}
