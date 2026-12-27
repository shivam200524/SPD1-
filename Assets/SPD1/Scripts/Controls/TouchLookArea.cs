using UnityEngine;
using UnityEngine.EventSystems;

namespace SPD1.Controls
{
    /// <summary>Invisible area that turns finger drags into camera movement.</summary>
    public sealed class TouchLookArea : TouchControl, IDragHandler, IInitializePotentialDragHandler
    {
        private Vector2 _pendingDelta;

        public Vector2 ConsumeDelta()
        {
            Vector2 delta = _pendingDelta;
            _pendingDelta = Vector2.zero;
            return delta;
        }

        public void OnInitializePotentialDrag(PointerEventData eventData) => eventData.useDragThreshold = false;

        public void OnDrag(PointerEventData eventData)
        {
            if (Owns(eventData))
            {
                _pendingDelta += eventData.delta / Mathf.Max(1, Screen.height);
            }
        }

        protected override void OnPressed(PointerEventData eventData) => _pendingDelta = Vector2.zero;

        protected override void OnReleased()
        {
        }
    }
}
