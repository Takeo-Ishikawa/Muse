using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        [SerializeField] ZoneSO currentZone;
        [SerializeField] BalanceSO balance;
        public SaveData Save { get; private set; }
        public ZoneSO CurrentZone => currentZone;
        public bool IsPaused { get; private set; }
        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Save = SaveSystem.Load();
            // Cada abertura do app abre uma nova janela offline; o resgate
            // continua sendo uma unica vez por retorno (OfflineRewards).
            Save.offlineRewardClaimed = false;
        }
        public void StartGame(ZoneSO zone)
        {
            currentZone = zone;
            IsPaused = false;
            Time.timeScale = 1f;
        }
        public void PauseGame(bool paused)
        {
            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            if (paused) SaveSystem.Save(Save);
        }
        public void SaveProgress() => SaveSystem.Save(Save);
        void OnApplicationPause(bool paused) { if (paused) SaveSystem.Save(Save); }
        void OnApplicationQuit() => SaveSystem.Save(Save);
    }
}
