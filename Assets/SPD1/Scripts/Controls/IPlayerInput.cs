using UnityEngine;

namespace SPD1.Controls
{
    /// <summary>
    /// Everything gameplay code may ask of the player's controls. The controller and camera depend
    /// on this interface, so touch controls can be swapped for a gamepad without changing them.
    /// </summary>
    public interface IPlayerInput
    {
        /// <summary>Movement stick. X is right, Y is forward, length is 0 to 1.</summary>
        Vector2 Move { get; }

        bool SprintHeld { get; }

        /// <summary>True once per jump press.</summary>
        bool ConsumeJump();

        /// <summary>
        /// Look movement since the last call, as a fraction of screen height, so it feels the same
        /// on every screen resolution.
        /// </summary>
        Vector2 ConsumeLook();
    }
}
