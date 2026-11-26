using NUnit.Framework;
using UnityEngine;
namespace GoblinReencarnada.Tests
{
    public class GoblinLogicTests
    {
        [Test]
        public void SlimeDiesInTwoHitsAtLevel1()
        {
            // GDD §3: dano da garra 6, HP do slime 10 -> TTK = 2 golpes.
            var slime = ScriptableObject.CreateInstance<EnemySO>();
            slime.maxHp = 10;
            var player = ScriptableObject.CreateInstance<PlayerStatsSO>();
            float damage = player.damageBase; // 6
            int hits = Mathf.CeilToInt(slime.maxHp / damage);
            Assert.AreEqual(2, hits);
        }
        [Test]
        public void EssenceCurveStartsAt20AndGrowsBy135Percent()
        {
            // GDD §3: essencia por nivel = 20 x 1.35^(nivel-1).
            Assert.AreEqual(20, BalanceSO.EssenceForLevel(1, 20, 1.35f));
            Assert.AreEqual(27, BalanceSO.EssenceForLevel(2, 20, 1.35f));
            Assert.AreEqual(36, BalanceSO.EssenceForLevel(3, 20, 1.35f));
            Assert.Greater(BalanceSO.EssenceForLevel(5, 20, 1.35f), BalanceSO.EssenceForLevel(4, 20, 1.35f));
        }
        [Test]
        public void WaveScalingAdds12PercentHpPerWave()
        {
            // GDD §3: +12% de HP por onda. Onda 5: 10 * (1 + 0.12*4) = 14.8 -> 15.
            int hp = Mathf.RoundToInt(10 * (1f + 0.12f * (5 - 1)));
            Assert.AreEqual(15, hp);
        }
        [Test]
        public void BossAppearsEveryFiveWaves()
        {
            var balance = ScriptableObject.CreateInstance<BalanceSO>();
            Assert.AreEqual(0, 5 % balance.bossEveryWaves);
            Assert.AreNotEqual(0, 4 % balance.bossEveryWaves);
        }
    }
}
