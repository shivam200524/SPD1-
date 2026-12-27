using UnityEngine;
using UnityEngine.EventSystems;

namespace SPD1.Controls
{
    /// <summary>On-screen movement stick. Put it on the round background image.</summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class VirtualJoystick : TouchControl, IDragHandler, IInitializePotentialDragHandler
    {
        [SerializeField, Range(0f, 0.5f)] private float deadZone = 0.12f;
        [SerializeField] private RectTransform knob;

        private RectTransform _rect;

        /// <summary>X is right, Y is up, length is 0 to 1.</summary>
        public Vector2 Value { get; private set; }

        public void SetKnob(RectTransform knobTransform) => knob = knobTransform;

        private void Awake() => _rect = (RectTransform)transform;

        public void OnInitializePotentialDrag(PointerEventData eventData) => eventData.useDragThreshold = false;

        public void OnDrag(PointerEventData eventData)
        {
            if (Owns(eventData))
            {
                UpdateValue(eventData);
            }
        }

        protected override void OnPressed(PointerEventData eventData) => UpdateValue(eventData);

        protected override void OnReleased()
        {
            Value = Vector2.zero;
            MoveKnob(Vector2.zero);
        }

        private void UpdateValue(PointerEventData eventData)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _rect, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
            {
                return;
            }

            float radius = _rect.rect.width * 0.5f;
            if (radius <= 0f)
            {
                return;
            }

            Vector2 raw = Vector2.ClampMagnitude((localPoint - _rect.rect.center) / radius, 1f);
            MoveKnob(raw * radius);

            // Rescale so movement starts from zero at the edge of the dead zone instead of jumping.
            float strength = Mathf.InverseLerp(deadZone, 1f, raw.magnitude);
            Value = raw.normalized * strength;
        }

        private void MoveKnob(Vector2 position)
        {
            if (knob != null)
            {
                knob.anchoredPosition = position;
            }
        }
    }
}
