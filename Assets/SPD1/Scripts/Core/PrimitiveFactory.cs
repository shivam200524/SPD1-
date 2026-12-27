using UnityEngine;

namespace SPD1.Core
{
    /// <summary>
    /// Builds simple placeholder shapes from Unity's built-in meshes. Components are added by type
    /// so that Android code stripping keeps them, which GameObject.CreatePrimitive does not promise.
    /// </summary>
    public static class PrimitiveFactory
    {
        public const string Cube = "Cube.fbx";
        public const string Sphere = "New-Sphere.fbx";
        public const string Capsule = "New-Capsule.fbx";

        /// <summary>Creates a shape without a collider.</summary>
        public static GameObject CreateVisual(
            string mesh, string name, Transform parent, Vector3 localPosition, Vector3 scale, Material material)
        {
            var shape = new GameObject(name);
            shape.transform.SetParent(parent, false);
            shape.transform.localPosition = localPosition;
            shape.transform.localScale = scale;
            shape.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>(mesh);
            shape.AddComponent<MeshRenderer>().sharedMaterial = material;
            return shape;
        }

        /// <summary>Creates a box that blocks the player and camera.</summary>
        public static GameObject CreateSolidBox(
            string name, Transform parent, Vector3 localPosition, Vector3 scale, Material material)
        {
            GameObject box = CreateVisual(Cube, name, parent, localPosition, scale, material);
            box.AddComponent<BoxCollider>();
            return box;
        }
    }
}
