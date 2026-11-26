using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    public class ObjectPool : MonoBehaviour
    {
        [SerializeField] GameObject prefab;
        [SerializeField] int initialSize = 20;
        readonly Queue<GameObject> available = new Queue<GameObject>();
        readonly List<GameObject> all = new List<GameObject>();
        void Awake() { for (int i = 0; i < initialSize; i++) CreateOne(); }
        GameObject CreateOne()
        {
            var go = Instantiate(prefab, transform);
            go.SetActive(false);
            available.Enqueue(go);
            all.Add(go);
            return go;
        }
        public GameObject Get(Vector3 position, Quaternion rotation)
        {
            var go = available.Count > 0 ? available.Dequeue() : CreateOne();
            go.transform.SetPositionAndRotation(position, rotation);
            go.SetActive(true);
            return go;
        }
        public void Release(GameObject go)
        {
            if (go == null) return;
            go.SetActive(false);
            available.Enqueue(go);
        }
        public int ActiveCount => all.Count - available.Count;
    }
}
