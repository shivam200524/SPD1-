using System;
using UnityEngine;

namespace SPD1.Player
{
    /// <summary>All movement tuning values. Distances are metres, speeds are metres per second.</summary>
    [Serializable]
    public sealed class PlayerMovementSettings
    {
        [Header("Speed")]
        [Min(0f)] public float runSpeed = 4.5f;
        [Min(0f)] public float sprintSpeed = 7f;
        [Min(0f)] public float acceleration = 18f;
        [Min(0f)] public float deceleration = 24f;

        [Tooltip("Share of ground acceleration that is available in the air.")]
        [Range(0f, 1f)] public float airControl = 0.35f;

        [Tooltip("Seconds to turn towards the movement direction.")]
        [Min(0f)] public float turnSmoothTime = 0.1f;

        [Header("Jump")]
        [Min(0f)] public float jumpHeight = 1.2f;
        [Min(0.1f)] public float gravity = 20f;
        [Min(0f)] public float maxFallSpeed = 40f;

        [Tooltip("Seconds after leaving a ledge when a jump still works.")]
        [Min(0f)] public float coyoteTime = 0.12f;

        [Tooltip("Seconds before landing when a jump press is remembered.")]
        [Min(0f)] public float jumpBufferTime = 0.12f;

        [Header("Ground")]
        [Tooltip("Downward speed on the ground. Keeps the player attached when walking down slopes.")]
        [Min(0f)] public float groundStickSpeed = 6f;

        [Tooltip("Falling below this height returns the player to the start point.")]
        public float respawnHeight = -30f;
    }
}
