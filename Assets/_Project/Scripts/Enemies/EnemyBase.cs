using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    [RequireComponent(typeof(EnemyAI))]
    public class EnemyBase : MonoBehaviour
    {
        [SerializeField] EnemySO data;
        public EnemySO Data => data;
        public float Hp { get; private set; }
        public float MaxHp { get; private set; }
        public bool IsAlive => Hp > 0f;
        public int Wave { get; private set; } = 1;
        public event Action<EnemyBase> OnDied;
        EnemyAI ai;
        void Awake() => ai = GetComponent<EnemyAI>();
        public void Init(EnemySO so, int wave)
        {
            data = so;
            Wave = Mathf.Max(1, wave);
            float hpScale = 1f + 0.12f * (Wave - 1);
            MaxHp = Mathf.RoundToInt(so.maxHp * hpScale);
            Hp = MaxHp;
            if (ai != null) ai.Setup(so);
        }
        public void TakeDamage(float dmg, Vector2 from)
        {
            if (!IsAlive) return;
            if (data != null && data.frontalShield)
            {
                Vector2 toAttacker = ((Vector2)transform.position - from).normalized;
                Vector2 facing = transform.right;
                if (Vector2.Dot(toAttacker, facing) < 0f) dmg *= 1f - data.frontalDamageReduction;
            }
            Hp -= dmg;
            if (Hp <= 0f) { Hp = 0f; Die(); }
        }
        void Die()
        {
            OnDied?.Invoke(this);
            EventBus.RaiseEnemyDied(this);
            if (data != null && data.isBoss) EventBus.RaiseBossDefeated(data);
            gameObject.SetActive(false);
        }
    }
}
