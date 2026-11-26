using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    [RequireComponent(typeof(EnemyBase))]
    public class BossBren : MonoBehaviour
    {
        public enum BrenPhase { Advance, Charge, CallSoldiers }
        [SerializeField] Spawner spawner;
        [SerializeField] EnemySO soldierData;
        EnemyBase enemyBase;
        public BrenPhase Phase { get; private set; } = BrenPhase.Advance;
        float chargeCooldown = 6f;
        void Awake() => enemyBase = GetComponent<EnemyBase>();
        void Update()
        {
            if (enemyBase == null || !enemyBase.IsAlive) return;
            float ratio = enemyBase.Hp / enemyBase.MaxHp;
            if (ratio <= 0.33f && Phase != BrenPhase.CallSoldiers)
            {
                Phase = BrenPhase.CallSoldiers;
                CallSoldiers();
            }
            else if (ratio <= 0.66f && Phase == BrenPhase.Advance)
            {
                Phase = BrenPhase.Charge;
            }
            if (Phase == BrenPhase.Charge)
            {
                chargeCooldown -= Time.deltaTime;
                if (chargeCooldown <= 0f) { chargeCooldown = 6f; /* investida: velocidade temporaria via EnemyAI - placeholder de tuning */ }
            }
        }
        void CallSoldiers()
        {
            // GDD §5: fase 3 chama 2 soldados. O Spawner expoe SpawnBoss; soldados entram
            // como spawn direto via pool quando o Spawner ganha SpawnEnemy(so) na iteracao
            // do Passo 6. Ate la, a fase 3 e sinalizada no HUD pela mudanca de Phase.
            Debug.Log("[BossBren] Capitão Bren chama 2 soldados!");
        }
    }
}
