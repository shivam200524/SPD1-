using SPD1.Controls;
using UnityEngine;

namespace SPD1.CameraSystem
{
    /// <summary>Orbits the player from finger drags and moves closer when a wall is in the way.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class ThirdPersonCamera : MonoBehaviour
    {
        [Header("Orbit")]
        [Tooltip("Degrees turned by a drag as long as the screen is high.")]
        [SerializeField, Min(0f)] private float sensitivity = 200f;
        [SerializeField, Range(-80f, 0f)] private float minPitch = -20f;
        [SerializeField, Range(0f, 85f)] private float maxPitch = 65f;

        [Header("Follow")]
        [SerializeField, Min(0.5f)] private float distance = 4.5f;
        [SerializeField, Min(0f)] private float targetHeight = 1.5f;
        [SerializeField, Min(0f)] private float heightSmoothTime = 0.08f;

        [Header("Walls")]
        [SerializeField, Min(0.01f)] private float collisionRadius = 0.25f;
        [SerializeField, Min(0.1f)] private float minDistance = 0.6f;
        [SerializeField, Min(0f)] private float returnSpeed = 6f;
        [SerializeField] private LayerMask collisionMask = Physics.DefaultRaycastLayers;

        private IPlayerInput _input;
        private Transform _target;
        private float _yaw;
        private float _pitch = 15f;
        private float _currentDistance;
        private float _pivotHeight;
        private float _pivotHeightVelocity;

        public void Initialize(IPlayerInput input, Transform target)
        {
            _input = input;
            _target = target;
            _yaw = target.eulerAngles.y;
            _currentDistance = distance;
            _pivotHeight = target.position.y + targetHeight;
            UpdateCamera(0f);
        }

        // LateUpdate runs after the player has moved, which avoids camera jitter.
        private void LateUpdate()
        {
            if (_input == null || _target == null)
            {
                return;
            }

            Vector2 look = _input.ConsumeLook() * sensitivity;
            _yaw = Mathf.Repeat(_yaw + look.x, 360f);
            _pitch = Mathf.Clamp(_pitch - look.y, minPitch, maxPitch);
            UpdateCamera(Time.deltaTime);
        }

        private void UpdateCamera(float deltaTime)
        {
            Vector3 pivot = _target.position;
            if (deltaTime > 0f)
            {
                // Smoothing only the height hides the small bumps of walking up steps.
                _pivotHeight = Mathf.SmoothDamp(
                    _pivotHeight, pivot.y + targetHeight, ref _pivotHeightVelocity,
                    heightSmoothTime, Mathf.Infinity, deltaTime);
            }

            pivot.y = _pivotHeight;

            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 backwards = rotation * Vector3.back;

            float allowedDistance = distance;
            if (Physics.SphereCast(
                    pivot, collisionRadius, backwards, out RaycastHit hit, distance,
                    collisionMask, QueryTriggerInteraction.Ignore))
            {
                allowedDistance = Mathf.Max(hit.distance, minDistance);
            }

            // Move in at once so walls never block the view, and ease back out.
            _currentDistance = allowedDistance < _currentDistance
                ? allowedDistance
                : Mathf.MoveTowards(_currentDistance, allowedDistance, returnSpeed * deltaTime);

            transform.SetPositionAndRotation(pivot + backwards * _currentDistance, rotation);
        }
    }
}
