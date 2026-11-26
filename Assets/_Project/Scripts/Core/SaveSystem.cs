using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    public static class SaveSystem
    {
        public const string FileName = "save.json";
        public static string SavePath => System.IO.Path.Combine(Application.persistentDataPath, FileName);
        public static SaveData Load()
        {
            try
            {
                if (!System.IO.File.Exists(SavePath)) return new SaveData();
                return JsonUtility.FromJson<SaveData>(System.IO.File.ReadAllText(SavePath)) ?? new SaveData();
            }
            catch (Exception e) { Debug.LogWarning("[SaveSystem] Load falhou: " + e.Message); return new SaveData(); }
        }
        public static void Save(SaveData data)
        {
            try
            {
                data.lastSeenUtc = DateTime.UtcNow.ToString("o");
                System.IO.File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
            }
            catch (Exception e) { Debug.LogWarning("[SaveSystem] Save falhou: " + e.Message); }
        }
        public static TimeSpan AwayTime(SaveData data)
        {
            if (string.IsNullOrEmpty(data.lastSeenUtc)) return TimeSpan.Zero;
            if (!DateTime.TryParse(data.lastSeenUtc, null, System.Globalization.DateTimeStyles.RoundtripKind, out var last)) return TimeSpan.Zero;
            var away = DateTime.UtcNow - last;
            return away < TimeSpan.Zero ? TimeSpan.Zero : away;
        }
    }
}
