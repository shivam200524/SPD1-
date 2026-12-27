using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SPD1.Controls
{
    /// <summary>
    /// Builds the on-screen controls in code, because this project is developed without the Unity
    /// Editor. Sizes are in units of a 1080-high screen.
    /// </summary>
    public static class TouchControlsFactory
    {
        private const int CircleTextureSize = 128;

        private static readonly Color BackgroundColor = new Color(0f, 0f, 0f, 0.35f);
        private static readonly Color ForegroundColor = new Color(1f, 1f, 1f, 0.6f);

        public static IPlayerInput Create()
        {
            CreateEventSystem();
            RectTransform root = CreateCanvas();
            Sprite circle = CreateCircleSprite();

            // Created first so it sits behind the joystick and buttons.
            Image lookImage = CreateImage("Look Area", root, null, Color.clear);
            lookImage.rectTransform.anchorMin = new Vector2(0.4f, 0f);
            lookImage.rectTransform.anchorMax = Vector2.one;
            lookImage.rectTransform.offsetMin = Vector2.zero;
            lookImage.rectTransform.offsetMax = Vector2.zero;
            var lookArea = lookImage.gameObject.AddComponent<TouchLookArea>();

            VirtualJoystick joystick = CreateJoystick(root, circle);
            TouchButton jump = CreateButton("Jump", root, circle, new Vector2(-180f, 180f), 200f);
            TouchButton sprint = CreateButton("Sprint", root, circle, new Vector2(-400f, 130f), 160f);

            return new TouchPlayerInput(joystick, lookArea, jump, sprint);
        }

        private static void CreateEventSystem()
        {
            if (EventSystem.current == null)
            {
                new GameObject("Event System", typeof(EventSystem), typeof(StandaloneInputModule));
            }
        }

        private static RectTransform CreateCanvas()
        {
            var canvasObject = new GameObject("Touch Controls", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f;

            var safeArea = new GameObject("Safe Area", typeof(RectTransform));
            safeArea.transform.SetParent(canvasObject.transform, false);
            safeArea.AddComponent<SafeAreaFitter>();
            return (RectTransform)safeArea.transform;
        }

        private static VirtualJoystick CreateJoystick(RectTransform root, Sprite circle)
        {
            Image background = CreateImage("Joystick", root, circle, BackgroundColor);
            Place(background.rectTransform, Vector2.zero, new Vector2(240f, 240f), 320f);

            Image knob = CreateImage("Knob", background.rectTransform, circle, ForegroundColor);
            Place(knob.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, 130f);
            knob.raycastTarget = false;

            var joystick = background.gameObject.AddComponent<VirtualJoystick>();
            joystick.SetKnob(knob.rectTransform);
            return joystick;
        }

        private static TouchButton CreateButton(string label, RectTransform root, Sprite circle, Vector2 position, float size)
        {
            Image image = CreateImage(label + " Button", root, circle, BackgroundColor);
            Place(image.rectTransform, new Vector2(1f, 0f), position, size);

            var textObject = new GameObject("Label", typeof(RectTransform));
            textObject.transform.SetParent(image.transform, false);
            var text = textObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = label;
            text.fontSize = 36;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.raycastTarget = false;
            Place(text.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, size);

            return image.gameObject.AddComponent<TouchButton>();
        }

        private static Image CreateImage(string name, Transform parent, Sprite sprite, Color color)
        {
            var imageObject = new GameObject(name, typeof(RectTransform));
            imageObject.transform.SetParent(parent, false);
            var image = imageObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            return image;
        }

        private static void Place(RectTransform rect, Vector2 anchor, Vector2 position, float size)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(size, size);
        }

        private static Sprite CreateCircleSprite()
        {
            var texture = new Texture2D(CircleTextureSize, CircleTextureSize, TextureFormat.RGBA32, false)
            {
                name = "Circle",
                wrapMode = TextureWrapMode.Clamp
            };

            var pixels = new Color32[CircleTextureSize * CircleTextureSize];
            float center = (CircleTextureSize - 1) * 0.5f;
            float radius = CircleTextureSize * 0.5f - 1f;
            for (int y = 0; y < CircleTextureSize; y++)
            {
                for (int x = 0; x < CircleTextureSize; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                    var alpha = (byte)(Mathf.Clamp01(radius - distance) * 255f);
                    pixels[y * CircleTextureSize + x] = new Color32(255, 255, 255, alpha);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(
                texture, new Rect(0f, 0f, CircleTextureSize, CircleTextureSize), new Vector2(0.5f, 0.5f));
        }
    }
}
