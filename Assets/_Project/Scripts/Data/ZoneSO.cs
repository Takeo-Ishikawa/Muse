using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    [CreateAssetMenu(fileName = "ZoneSO", menuName = "Goblin/ZoneSO")]
    public class ZoneSO : ScriptableObject
    {
        public string zoneName = "Clareira de Pedramole";
        public int zoneId = 1;
        public string paletteName = "Floresta";
        public Color backgroundColor = new Color(0.12f, 0.25f, 0.14f, 1f);
        public EnemySO[] enemies;
        public EnemySO boss;
        public float waveHpScale = 0.12f;
        public int maxSimultaneous = 40;
        public string description;
    }
}
