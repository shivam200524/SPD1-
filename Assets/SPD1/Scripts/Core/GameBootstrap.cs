using SPD1.CameraSystem;
using SPD1.Controls;
using SPD1.Player;
using UnityEngine;
using UnityEngine.Rendering;

namespace SPD1.Core
{
    /// <summary>
    /// The only object stored in the Main scene. It creates everything else when the game starts, so
    /// the game can be changed from text files without the Unity Editor.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        private const int IgnoreRaycastLayer = 2;

        [SerializeField, Range(30, 120)] private int targetFrameRate = 60;

        [Header("Materials")]
        [SerializeField] private Material groundMaterial;
        [SerializeField] private Material obstacleMaterial;
        [SerializeField] private Material bodyMaterial;
        [SerializeField] private Material skinMaterial;

        private void Awake()
        {
            Application.targetFrameRate = targetFrameRate;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            CreateLighting();
            TestGround.Create(groundMaterial, obstacleMaterial);

            IPlayerInput input = TouchControlsFactory.Create();
            ThirdPersonController player = CreatePlayer(new Vector3(0f, 0.1f, 0f));
            ThirdPersonCamera playerCamera = CreateCamera();

            playerCamera.Initialize(input, player.transform);
            player.Initialize(input, playerCamera.transform);
        }

        private static void CreateLighting()
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.5f, 0.58f);

            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.96f, 0.88f);
            sun.intensity = 1.1f;
            sun.shadows = LightShadows.Hard;
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        private static ThirdPersonCamera CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            var view = cameraObject.AddComponent<Camera>();
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = new Color(0.53f, 0.74f, 0.92f);
            view.fieldOfView = 60f;
            view.nearClipPlane = 0.1f;
            view.farClipPlane = 300f;
            cameraObject.AddComponent<AudioListener>();
            return cameraObject.AddComponent<ThirdPersonCamera>();
        }

        private ThirdPersonController CreatePlayer(Vector3 position)
        {
            // This layer keeps the camera's wall check from hitting the player.
            var player = new GameObject("Player") { layer = IgnoreRaycastLayer, tag = "Player" };
            player.transform.position = position;

            var body = player.AddComponent<CharacterController>();
            body.height = 1.8f;
            body.radius = 0.3f;
            body.center = new Vector3(0f, 0.9f + body.skinWidth, 0f);
            body.slopeLimit = 45f;
            body.stepOffset = 0.3f;
            body.minMoveDistance = 0f;

            CreatePlaceholderBody(player.transform);
            return player.AddComponent<ThirdPersonController>();
        }

        // Stand-in shapes until a real character model with animations is added.
        private void CreatePlaceholderBody(Transform player)
        {
            PrimitiveFactory.CreateVisual(PrimitiveFactory.Capsule, "Torso", player,
                new Vector3(0f, 1.05f, 0f), new Vector3(0.45f, 0.4f, 0.3f), bodyMaterial);
            PrimitiveFactory.CreateVisual(PrimitiveFactory.Sphere, "Head", player,
                new Vector3(0f, 1.62f, 0f), Vector3.one * 0.32f, skinMaterial);
            PrimitiveFactory.CreateVisual(PrimitiveFactory.Cube, "Nose", player,
                new Vector3(0f, 1.62f, 0.17f), Vector3.one * 0.07f, skinMaterial);

            for (int side = -1; side <= 1; side += 2)
            {
                PrimitiveFactory.CreateVisual(PrimitiveFactory.Capsule, "Leg", player,
                    new Vector3(side * 0.11f, 0.38f, 0f), new Vector3(0.17f, 0.38f, 0.17f), bodyMaterial);
                PrimitiveFactory.CreateVisual(PrimitiveFactory.Capsule, "Arm", player,
                    new Vector3(side * 0.29f, 1.05f, 0f), new Vector3(0.12f, 0.33f, 0.12f), skinMaterial);
            }
        }
    }
}
