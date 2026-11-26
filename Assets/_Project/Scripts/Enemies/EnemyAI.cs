using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    public interface IMoveBehaviour
    {
        Vector2 Move(Transform self, Transform target, float speed, float deltaTime);
    }
    public class StraightMove : IMoveBehaviour
    {
        public Vector2 Move(Transform self, Transform target, float speed, float dt)
            => Vector2.MoveTowards(self.position, target.position, speed * dt);
    }
    public class ZigzagMove : IMoveBehaviour
    {
        float t;
        public Vector2 Move(Transform self, Transform target, float speed, float dt)
        {
            t += dt * 4f;
            Vector2 dir = ((Vector2)target.position - (Vector2)self.position).normalized;
            Vector2 perp = new Vector2(-dir.y, dir.x) * Mathf.Sin(t) * 0.6f;
            return (Vector2)self.position + (dir + perp).normalized * speed * dt;
        }
    }
    public class KeepDistanceMove : IMoveBehaviour
    {
        public Vector2 Move(Transform self, Transform target, float speed, float dt)
        {
            float d = Vector2.Distance(self.position, target.position);
            Vector2 dir = ((Vector2)self.position - (Vector2)target.position).normalized;
            if (d < 3f) return (Vector2)self.position + dir * speed * dt;
            if (d > 5f) return Vector2.MoveTowards(self.position, target.position, speed * dt);
            return self.position;
        }
    }
    public class FleeMove : IMoveBehaviour
    {
        public Vector2 Move(Transform self, Transform target, float speed, float dt)
        {
            Vector2 dir = ((Vector2)self.position - (Vector2)target.position).normalized;
            return (Vector2)self.position + dir * speed * dt;
        }
    }
    public class StationaryMove : IMoveBehaviour
    {
        public Vector2 Move(Transform self, Transform target, float speed, float dt) => self.position;
    }
    [RequireComponent(typeof(EnemyBase))]
    public class EnemyAI : MonoBehaviour
    {
        EnemySO data;
        EnemyBase enemyBase;
        IMoveBehaviour behaviour = new StraightMove();
        Transform player;
        void Awake() => enemyBase = GetComponent<EnemyBase>();
        public void Setup(EnemySO so)
        {
            data = so;
            behaviour = so.behaviour switch
            {
                MoveBehaviourType.Zigzag => new ZigzagMove(),
                MoveBehaviourType.KeepDistance => new KeepDistanceMove(),
                MoveBehaviourType.Flee => new FleeMove(),
                MoveBehaviourType.Stationary => new StationaryMove(),
                _ => new StraightMove(),
            };
            var p = GameObject.FindWithTag("Player");
            if (p != null) player = p.transform;
        }
        void Update()
        {
            if (data == null || player == null || enemyBase == null || !enemyBase.IsAlive) return;
            var behaviourToUse = behaviour;
            if (data.fleesWhenWeak && enemyBase.Hp < enemyBase.MaxHp * data.fleeHpThreshold)
                behaviourToUse = new FleeMove();
            transform.position = behaviourToUse.Move(transform, player, data.moveSpeed, Time.deltaTime);
        }
    }
}
