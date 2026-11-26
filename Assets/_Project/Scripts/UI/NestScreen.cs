using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    public class NestScreen : MonoBehaviour
    {
        [SerializeField] GameObject panel;
        [SerializeField] TMPro.TextMeshProUGUI bonesText;
        // 3 upgrades permanentes do Ninho (GDD §6): valores editaveis aqui, sem hardcode de balanceamento de combate.
        [SerializeField] int[] nestCosts = (5, 10, 20);
        public void Show()
        {
            if (panel != null) panel.SetActive(true);
            Refresh();
        }
        public void Refresh()
        {
            int bones = GameManager.Instance != null ? GameManager.Instance.Save.bones : 0;
            if (bonesText != null) bonesText.text = "Ossos: " + bones;
        }
        public void BuyNestUpgrade(int index)
        {
            if (GameManager.Instance == null || index < 0 || index >= nestCosts.Length) return;
            if (GameManager.Instance.Save.bones < nestCosts[index]) return;
            GameManager.Instance.Save.bones -= nestCosts[index];
            SaveSystem.Save(GameManager.Instance.Save);
            Refresh();
        }
    }
}
