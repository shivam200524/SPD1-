using UnityEngine;

namespace SPD1.Controls
{
    /// <summary>Combines the on-screen controls into one <see cref="IPlayerInput"/>.</summary>
    public sealed class TouchPlayerInput : IPlayerInput
    {
        private readonly VirtualJoystick _joystick;
        private readonly TouchLookArea _lookArea;
        private readonly TouchButton _jumpButton;
        private readonly TouchButton _sprintButton;

        public TouchPlayerInput(
            VirtualJoystick joystick,
            TouchLookArea lookArea,
            TouchButton jumpButton,
            TouchButton sprintButton)
        {
            _joystick = joystick;
            _lookArea = lookArea;
            _jumpButton = jumpButton;
            _sprintButton = sprintButton;
        }

        public Vector2 Move => _joystick.Value;

        public bool SprintHeld => _sprintButton.IsHeld;

        public bool ConsumeJump() => _jumpButton.ConsumePress();

        public Vector2 ConsumeLook() => _lookArea.ConsumeDelta();
    }
}
