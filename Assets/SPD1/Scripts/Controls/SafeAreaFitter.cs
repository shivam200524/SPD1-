using UnityEngine;

namespace SPD1.Controls
{
    /// <summary>Keeps controls clear of camera notches and rounded corners.</summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        private RectTransform _rect;
        private Rect _appliedArea;
        private Vector2Int _appliedScreen;

        private void Awake()
        {
            _rect = (RectTransform)transform;
            Apply();
        }

        // The safe area changes when the phone is turned around in landscape.
        private void Update() => Apply();

        private void Apply()
        {
            Rect area = Screen.safeArea;
            var screen = new Vector2Int(Screen.width, Screen.height);
            if (screen.x <= 0 || screen.y <= 0 || (area == _appliedArea && screen == _appliedScreen))
            {
                return;
            }

            _appliedArea = area;
            _appliedScreen = screen;
            _rect.anchorMin = new Vector2(area.xMin / screen.x, area.yMin / screen.y);
            _rect.anchorMax = new Vector2(area.xMax / screen.x, area.yMax / screen.y);
            _rect.offsetMin = Vector2.zero;
            _rect.offsetMax = Vector2.zero;
        }
    }
}
