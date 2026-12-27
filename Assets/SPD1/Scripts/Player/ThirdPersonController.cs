using SPD1.Controls;
using UnityEngine;

namespace SPD1.Player
{
    /// <summary>
    /// Moves the player relative to the camera, with acceleration, sprint, jump, slopes and steps.
    /// Animation code can read <see cref="Speed"/>, <see cref="VerticalSpeed"/> and
    /// <see cref="IsGrounded"/>.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController))]
    public sealed class ThirdPersonController : MonoBehaviour
    {
        private const float MinTurnSpeed = 0.1f;

        [SerializeField] private PlayerMovementSettings settings = new PlayerMovementSettings();

        private CharacterController _body;
        private IPlayerInput _input;
        private Transform _camera;

        private Vector3 _planarVelocity;
        private float _verticalSpeed;
        private float _turnVelocity;
        private float _coyoteTimer;
        private float _jumpBufferTimer;

        private Vector3 _spawnPosition;
        private Quaternion _spawnRotation;

        /// <summary>Horizontal speed in metres per second.</summary>
        public float Speed => _planarVelocity.magnitude;

        public float VerticalSpeed => _verticalSpeed;

        public bool IsGrounded { get; private set; }

        /// <summary>Connects the controls and camera. The player stands still until this is called.</summary>
        public void Initialize(IPlayerInput input, Transform cameraTransform)
        {
            _input = input;
            _camera = cameraTransform;
        }

        /// <summary>Moves the player instantly and stops all movement.</summary>
        public void Teleport(Vector3 position, Quaternion rotation)
        {
            // An enabled CharacterController overwrites direct changes to the transform.
            _body.enabled = false;
            transform.SetPositionAndRotation(position, rotation);
            _body.enabled = true;

            _planarVelocity = Vector3.zero;
            _verticalSpeed = 0f;
            _turnVelocity = 0f;
            _coyoteTimer = 0f;
            _jumpBufferTimer = 0f;
        }

        private void Awake()
        {
            _body = GetComponent<CharacterController>();
            _spawnPosition = transform.position;
            _spawnRotation = transform.rotation;
        }

        private void Update()
        {
            if (_input == null || _camera == null || !_body.enabled)
            {
                return;
            }

            float deltaTime = Time.deltaTime;
            if (deltaTime <= 0f)
            {
                return;
            }

            UpdatePlanarVelocity(deltaTime);
            UpdateRotation(deltaTime);
            UpdateVerticalSpeed(deltaTime);
            Move(deltaTime);

            if (transform.position.y < settings.respawnHeight)
            {
                Teleport(_spawnPosition, _spawnRotation);
            }
        }

        private void UpdatePlanarVelocity(float deltaTime)
        {
            Vector2 move = Vector2.ClampMagnitude(_input.Move, 1f);

            Quaternion cameraYaw = Quaternion.Euler(0f, _camera.eulerAngles.y, 0f);
            Vector3 direction = cameraYaw * new Vector3(move.x, 0f, move.y);

            // A small push on the stick walks and a full push runs.
            float topSpeed = _input.SprintHeld ? settings.sprintSpeed : settings.runSpeed;
            Vector3 targetVelocity = direction * topSpeed;

            bool speedingUp = targetVelocity.sqrMagnitude >= _planarVelocity.sqrMagnitude;
            float rate = speedingUp ? settings.acceleration : settings.deceleration;
            if (!IsGrounded)
            {
                rate *= settings.airControl;
            }

            _planarVelocity = Vector3.MoveTowards(_planarVelocity, targetVelocity, rate * deltaTime);
        }

        private void UpdateRotation(float deltaTime)
        {
            if (_planarVelocity.sqrMagnitude < MinTurnSpeed * MinTurnSpeed)
            {
                _turnVelocity = 0f;
                return;
            }

            float targetYaw = Mathf.Atan2(_planarVelocity.x, _planarVelocity.z) * Mathf.Rad2Deg;
            float yaw = Mathf.SmoothDampAngle(
                transform.eulerAngles.y, targetYaw, ref _turnVelocity,
                settings.turnSmoothTime, Mathf.Infinity, deltaTime);
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        private void UpdateVerticalSpeed(float deltaTime)
        {
            _coyoteTimer = IsGrounded ? settings.coyoteTime : _coyoteTimer - deltaTime;
            _jumpBufferTimer = _input.ConsumeJump() ? settings.jumpBufferTime : _jumpBufferTimer - deltaTime;

            if (_jumpBufferTimer > 0f && _coyoteTimer > 0f)
            {
                _verticalSpeed = Mathf.Sqrt(2f * settings.gravity * settings.jumpHeight);
                _jumpBufferTimer = 0f;
                _coyoteTimer = 0f;
                IsGrounded = false;
                return;
            }

            _verticalSpeed = IsGrounded
                ? -settings.groundStickSpeed
                : Mathf.Max(_verticalSpeed - settings.gravity * deltaTime, -settings.maxFallSpeed);
        }

        private void Move(float deltaTime)
        {
            bool wasGrounded = IsGrounded;
            Vector3 velocity = _planarVelocity + Vector3.up * _verticalSpeed;
            CollisionFlags hits = _body.Move(velocity * deltaTime);
            IsGrounded = _verticalSpeed <= 0f && _body.isGrounded;

            if (wasGrounded && !IsGrounded)
            {
                // Walked off a ledge: start falling from rest, not from the ground-stick speed.
                _verticalSpeed = 0f;
            }

            if ((hits & CollisionFlags.Above) != 0 && _verticalSpeed > 0f)
            {
                _verticalSpeed = 0f;
            }

            if ((hits & CollisionFlags.Sides) != 0)
            {
                // Lose the speed a wall took away, so the player does not run on the spot against it.
                Vector3 actual = _body.velocity;
                actual.y = 0f;
                _planarVelocity = Vector3.ClampMagnitude(_planarVelocity, actual.magnitude);
            }
        }
    }
}
