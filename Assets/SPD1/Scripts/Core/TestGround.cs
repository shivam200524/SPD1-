using UnityEngine;

namespace SPD1.Core
{
    /// <summary>
    /// Temporary area for testing movement: ramps, steps, jump boxes and a wall. The city prototype
    /// replaces it in a later step.
    /// </summary>
    public static class TestGround
    {
        private const float GroundSize = 120f;
        private const float MetresPerTile = 4f;
        private const int StepCount = 8;

        public static void Create(Material groundMaterial, Material obstacleMaterial)
        {
            Transform root = new GameObject("Test Ground").transform;

            // The checker pattern makes the player's speed visible.
            var checkerMaterial = new Material(groundMaterial)
            {
                name = "Ground Checker",
                mainTexture = CreateCheckerTexture(),
                mainTextureScale = Vector2.one * (GroundSize / MetresPerTile)
            };

            PrimitiveFactory.CreateSolidBox(
                "Ground", root, new Vector3(0f, -0.5f, 0f), new Vector3(GroundSize, 1f, GroundSize), checkerMaterial);

            CreateRamp("Gentle Ramp", root, new Vector3(-8f, 0f, 10f), 20f, obstacleMaterial);
            CreateRamp("Steep Ramp", root, new Vector3(-14f, 0f, 10f), 40f, obstacleMaterial);

            for (int i = 0; i < StepCount; i++)
            {
                float height = 0.2f * (i + 1);
                PrimitiveFactory.CreateSolidBox(
                    "Step " + (i + 1), root, new Vector3(8f, height * 0.5f, 8f + i * 0.4f),
                    new Vector3(3f, height, 0.4f), obstacleMaterial);
            }

            PrimitiveFactory.CreateSolidBox(
                "Low Box", root, new Vector3(0f, 0.4f, 12f), new Vector3(2f, 0.8f, 2f), obstacleMaterial);
            PrimitiveFactory.CreateSolidBox(
                "High Box", root, new Vector3(0f, 0.9f, 15f), new Vector3(2f, 1.8f, 2f), obstacleMaterial);
            PrimitiveFactory.CreateSolidBox(
                "Camera Test Wall", root, new Vector3(0f, 2f, -10f), new Vector3(12f, 4f, 0.5f), obstacleMaterial);
        }

        private static void CreateRamp(string name, Transform root, Vector3 position, float angle, Material material)
        {
            GameObject ramp = PrimitiveFactory.CreateSolidBox(
                name, root, position, new Vector3(4f, 0.5f, 10f), material);
            ramp.transform.localRotation = Quaternion.Euler(-angle, 0f, 0f);
        }

        private static Texture2D CreateCheckerTexture()
        {
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false)
            {
                name = "Checker",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Repeat
            };

            var light = new Color32(255, 255, 255, 255);
            var dark = new Color32(205, 205, 205, 255);
            texture.SetPixels32(new[] { light, dark, dark, light });
            texture.Apply(false, true);
            return texture;
        }
    }
}
