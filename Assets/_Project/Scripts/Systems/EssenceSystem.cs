using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    public class EssenceSystem : MonoBehaviour
    {
        [SerializeField] ObjectPool orbPool;
        [SerializeField] PlayerStats playerStats;
        [SerializeField] Transform playerTransform;
        readonly List<GameObject> orbs = new List<GameObject>();
        void OnEnable() => EventBus.OnEnemyDied += OnEnemyDied;
        void OnDisable() => EventBus.OnEnemyDied -= OnEnemyDied;
        void OnEnemyDied(EnemyBase enemy)
        {
            if (enemy == null || enemy.Data == null) return;
            SpawnOrb(enemy.transform.position, enemy.Data.essenceValue);
            if (enemy.Data.boneDropChance > 0f && UnityEngine.Random.value < enemy.Data.boneDropChance)
            {
                if (GameManager.Instance != null) GameManager.Instance.Save.bones += 1;
            }
        }
        public void SpawnOrb(Vector3 position, float value)
        {
            if (orbPool == null) { playerStats?.AddEssence(value); return; }
            var orb = orbPool.Get(position, Quaternion.identity);
            var pickup = orb.GetComponent<EssenceOrbPickup>();
            if (pickup != null) pickup.Setup(value, this);
            orbs.Add(orb);
        }
        public void CollectOrb(GameObject orb, float value)
        {
            playerStats?.AddEssence(value);
            orbs.Remove(orb);
            orbPool?.Release(orb);
        }
        void Update()
        {
            if (playerTransform == null) return;
            for (int i = orbs.Count - 1; i >= 0; i--)
            {
                var orb = orbs[i];
                if (orb == null || !orb.activeSelf) continue;
                orb.transform.position = Vector2.MoveTowards(orb.transform.position, playerTransform.position, 6f * Time.deltaTime);
                if (Vector2.Distance(orb.transform.position, playerTransform.position) < 0.4f)
                {
                    var pickup = orb.GetComponent<EssenceOrbPickup>();
                    CollectOrb(orb, pickup != null ? pickup.Value : 1f);
                }
            }
        }
    }
    public class EssenceOrbPickup : MonoBehaviour
    {
        public float Value { get; private set; } = 1f;
        public void Setup(float value, EssenceSystem system) => Value = value;
    }
}
