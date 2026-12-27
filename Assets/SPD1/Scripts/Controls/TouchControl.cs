using UnityEngine;
using UnityEngine.EventSystems;

namespace SPD1.Controls
{
    /// <summary>
    /// Base for on-screen controls. Each control follows one finger only, so the joystick, camera
    /// and buttons can all be used at the same time.
    /// </summary>
    public abstract class TouchControl : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        private const int NoPointer = int.MinValue;

        private int _pointerId = NoPointer;

        public bool IsHeld => _pointerId != NoPointer;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (IsHeld)
            {
                return;
            }

            _pointerId = eventData.pointerId;
            OnPressed(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (Owns(eventData))
            {
                Release();
            }
        }

        protected bool Owns(PointerEventData eventData) => eventData.pointerId == _pointerId;

        protected abstract void OnPressed(PointerEventData eventData);

        protected abstract void OnReleased();

        private void OnDisable() => Release();

        // A phone call or app switch can swallow the finger-up event and leave a control stuck.
        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                Release();
            }
        }

        private void Release()
        {
            if (!IsHeld)
            {
                return;
            }

            _pointerId = NoPointer;
            OnReleased();
        }
    }
}
