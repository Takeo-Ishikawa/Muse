using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    [Serializable]
    public class SaveData
    {
        public int level = 1;
        public float essence;
        public int bones;
        public int evolutionStage = 1;
        public EvolutionRoute route = EvolutionRoute.None;
        public int zoneUnlocked = 1;
        public string lastSeenUtc = "";
        public float essencePerMinute;
        public bool offlineRewardClaimed;
    }
}
