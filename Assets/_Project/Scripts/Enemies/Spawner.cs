using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    public class Spawner : MonoBehaviour
    {
        [SerializeField] ZoneSO zone;
        [SerializeField] ObjectPool enemyPool;
        [SerializeField] BalanceSO balance;
        [SerializeField] Transform playerTransform;
        public int Wave { get; private set; }
        public int EnemiesAlive { get; private set; }
        public event Action<int> OnWaveStarted;
        public void StartWaves() => StartCoroutine(WaveLoop());
        System.Collections.IEnumerator WaveLoop()
        {
            while (true)
            {
                Wave++;
                OnWaveStarted?.Invoke(Wave);
                int toSpawn = Mathf.Min(Wave + 1, balance != null ? balance.maxEnemiesOnScreen : 40);
                for (int i = 0; i < toSpawn; i++)
                {
                    if (EnemiesAlive >= (balance != null ? balance.maxEnemiesOnScreen : 40)) break;
                    SpawnOne(PickEnemy());
                    yield return new WaitForSeconds(0.4f);
                }
                if (balance != null && Wave % balance.bossEveryWaves == 0) SpawnBoss(zone != null ? zone.boss : null);
                yield return new WaitForSeconds(8f);
            }
        }
        EnemySO PickEnemy()
        {
            if (zone == null || zone.enemies == null || zone.enemies.Length == 0) return null;
            return zone.enemies[UnityEngine.Random.Range(0, zone.enemies.Length)];
        }
        void SpawnOne(EnemySO so)
        {
            if (so == null || enemyPool == null) return;
            var go = enemyPool.Get(RandomSpawnPosition(), Quaternion.identity);
            var enemy = go.GetComponent<EnemyBase>();
            if (enemy == null) return;
            enemy.Init(so, Wave);
            EnemiesAlive++;
            Action<EnemyBase> handler = null;
            handler = _ => { EnemiesAlive--; enemy.OnDied -= handler; };
            enemy.OnDied += handler;
        }
        public void SpawnBoss(EnemySO boss)
        {
            if (boss == null) return;
            SpawnOne(boss);
        }
        Vector3 RandomSpawnPosition()
        {
            float angle = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
            float radius = 9f;
            Vector3 centre = playerTransform != null ? playerTransform.position : Vector3.zero;
            return centre + new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f);
        }
    }
}
