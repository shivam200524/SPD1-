using UnityEngine.EventSystems;

namespace SPD1.Controls
{
    /// <summary>On-screen button that can be held (sprint) or tapped (jump).</summary>
    public sealed class TouchButton : TouchControl
    {
        private bool _pressPending;

        public bool ConsumePress()
        {
            bool pressed = _pressPending;
            _pressPending = false;
            return pressed;
        }

        protected override void OnPressed(PointerEventData eventData) => _pressPending = true;

        protected override void OnReleased()
        {
        }
    }
}
