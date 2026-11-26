using System;
using System.Collections.Generic;
using UnityEngine;
namespace GoblinReencarnada
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(PlayerStats))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] Joystick joystick;
        Rigidbody2D rb;
        PlayerStats stats;
        Vector2 moveInput;
        void Awake() { rb = GetComponent<Rigidbody2D>(); stats = GetComponent<PlayerStats>(); }
        void Update() { moveInput = joystick != null ? joystick.Direction : Vector2.zero; }
        void FixedUpdate()
        {
            if (stats == null) return;
            rb.MovePosition(rb.position + moveInput * stats.MoveSpeed * Time.fixedDeltaTime);
        }
    }
}
