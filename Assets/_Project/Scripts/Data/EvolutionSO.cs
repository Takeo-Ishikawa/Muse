using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    public enum EvolutionRoute { None, Warrior, Shaman }
    [CreateAssetMenu(fileName = "EvolutionSO", menuName = "Goblin/EvolutionSO")]
    public class EvolutionSO : ScriptableObject
    {
        public int stage = 1;
        public string stageName = "Goblinzinha";
        public int requiredLevel = 1;
        public int requiredEssence;
        public bool requiresBossDefeated;
        public EvolutionRoute route = EvolutionRoute.None;
        public float speedMultiplier = 1f;
        public float damageMultiplier = 1f;
        public float huntRadiusBonus;
        public string unlocksAbility;
        public string visualPrefabName;
        public string description;
        public bool isPostPrototype;
    }
}
