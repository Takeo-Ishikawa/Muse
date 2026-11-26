using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    [RequireComponent(typeof(PlayerStats))]
    public class PlayerCombat : MonoBehaviour
    {
        [SerializeField] WeaponSO weapon;
        [SerializeField] LayerMask enemyLayer;
        [SerializeField] ObjectPool damageNumberPool;
        PlayerStats stats;
        float cooldown;
        void Awake() => stats = GetComponent<PlayerStats>();
        void Update()
        {
            if (stats == null || weapon == null) return;
            cooldown -= Time.deltaTime;
            if (cooldown > 0f) return;
            var target = FindNearestEnemy();
            if (target == null) return;
            cooldown = 1f / Mathf.Max(0.1f, stats.AttackRate);
            Attack(target);
        }
        EnemyBase FindNearestEnemy()
        {
            var hits = Physics2D.OverlapCircleAll(transform.position, stats.HuntRadius, enemyLayer);
            EnemyBase nearest = null;
            float best = float.MaxValue;
            foreach (var hit in hits)
            {
                var enemy = hit.GetComponent<EnemyBase>();
                if (enemy == null || !enemy.IsAlive) continue;
                float d = Vector2.SqrMagnitude((Vector2)hit.transform.position - (Vector2)transform.position);
                if (d < best) { best = d; nearest = enemy; }
            }
            return nearest;
        }
        void Attack(EnemyBase target)
        {
            if (weapon.isArc)
            {
                var hits = Physics2D.OverlapCircleAll(transform.position, stats.HuntRadius, enemyLayer);
                int count = 0;
                foreach (var hit in hits)
                {
                    if (count >= weapon.maxTargets) break;
                    var enemy = hit.GetComponent<EnemyBase>();
                    if (enemy != null && enemy.IsAlive) { enemy.TakeDamage(stats.Damage, transform.position); count++; }
                }
            }
            else
            {
                target.TakeDamage(stats.Damage, transform.position);
                if (UnityEngine.Random.value < stats.ExtraHitChance) target.TakeDamage(stats.Damage, transform.position);
            }
        }
    }
}
