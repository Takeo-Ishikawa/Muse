using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    public class PlayerStats : MonoBehaviour
    {
        [SerializeField] PlayerStatsSO baseStats;
        [SerializeField] WeaponSO weapon;
        [SerializeField] BalanceSO balance;
        public float Hp { get; private set; }
        public float MaxHp { get; private set; }
        public float Damage { get; private set; }
        public float AttackRate { get; private set; }
        public float HuntRadius { get; private set; }
        public float MoveSpeed { get; private set; }
        public int Level { get; private set; } = 1;
        public float Essence { get; private set; }
        public float EssenceMultiplier { get; private set; } = 1f;
        public float ExtraHitChance { get; private set; }
        public event Action OnLevelUp;
        public event Action OnDied;
        public event Action OnStatsChanged;
        public int EssenceToNextLevel => balance != null ? balance.EssenceForLevel(Level) : 20;
        void Awake() => RecalculateStats();
        public void RecalculateStats()
        {
            if (baseStats == null) return;
            MaxHp = baseStats.maxHpBase + baseStats.hpPerLevel * (Level - 1);
            Damage = baseStats.damageBase + baseStats.damagePerLevel * (Level - 1);
            AttackRate = Mathf.Min(baseStats.attackRateBase, baseStats.attackRateMax);
            HuntRadius = baseStats.huntRadiusBase;
            MoveSpeed = baseStats.moveSpeedBase;
            if (Hp <= 0f) Hp = MaxHp; else Hp = Mathf.Min(Hp, MaxHp);
            OnStatsChanged?.Invoke();
        }
        public void ApplyEvolution(EvolutionSO stage)
        {
            if (stage == null) return;
            Damage *= stage.damageMultiplier;
            MoveSpeed *= stage.speedMultiplier;
            HuntRadius += stage.huntRadiusBonus;
            OnStatsChanged?.Invoke();
        }
        public void ApplyUpgrade(UpgradeSO upgrade)
        {
            if (upgrade == null) return;
            Damage *= 1f + upgrade.damagePct;
            MoveSpeed *= 1f + upgrade.speedPct;
            HuntRadius *= 1f + upgrade.radiusPct;
            if (upgrade.maxHpFlat > 0f) { MaxHp += upgrade.maxHpFlat; Hp += upgrade.maxHpFlat; }
            AttackRate = Mathf.Min(AttackRate * (1f + upgrade.attackSpeedPct), baseStats != null ? baseStats.attackRateMax : 2.5f);
            EssenceMultiplier *= 1f + upgrade.essencePct;
            ExtraHitChance += upgrade.extraHitChance;
            OnStatsChanged?.Invoke();
        }
        public bool TrySpendEssence(float amount)
        {
            if (Essence < amount) return false;
            Essence -= amount;
            OnStatsChanged?.Invoke();
            return true;
        }
        public void AddEssence(float amount)
        {
            Essence += amount * EssenceMultiplier;
            EventBus.RaiseEssenceCollected(amount);
            while (Essence >= EssenceToNextLevel)
            {
                Essence -= EssenceToNextLevel;
                Level++;
                RecalculateStats();
                OnLevelUp?.Invoke();
                EventBus.RaiseLevelUp(Level);
            }
            OnStatsChanged?.Invoke();
        }
        public void TakeDamage(float amount)
        {
            Hp -= amount;
            if (Hp <= 0f) { Hp = 0f; OnDied?.Invoke(); }
            OnStatsChanged?.Invoke();
        }
        public void Heal(float amount) { Hp = Mathf.Min(MaxHp, Hp + amount); OnStatsChanged?.Invoke(); }
        public void HealOnEvolve(float pct) => Heal(MaxHp * pct);
    }
}
