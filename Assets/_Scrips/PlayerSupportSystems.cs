// ============================================================================
// FILE: PlayerSupportSystems.cs
// Chứa: Input Handler, Ground Check, Gait Calculator, Jump System
// ============================================================================

using UnityEngine;

namespace PlayerControllerSystem
{
    // ========== INPUT HANDLER ==========
    public class PlayerInputHandler
    {
        public readonly InputRead _inputReader;
        private readonly CameraController _cameraController;

        private bool _movementInputTapped;
        private bool _movementInputPressed;
        private bool _movementInputHeld;
        private const float BUTTON_HOLD_THRESHOLD = 0.15f;

        public Vector2 MoveComposite => _inputReader._moveComposite;
        public bool MovementInputTapped => _movementInputTapped;
        public bool MovementInputPressed => _movementInputPressed;
        public bool MovementInputHeld => _movementInputHeld;

        public PlayerInputHandler(InputRead inputReader, CameraController cameraController)
        {
            _inputReader = inputReader;
            _cameraController = cameraController;
        }

        public void CalculateInput()
        {
            if (_inputReader._movementInputDetected)
            {
                if (_inputReader._movementInputDuration == 0)
                {
                    _movementInputTapped = true;
                }
                else if (_inputReader._movementInputDuration > 0 &&
                        _inputReader._movementInputDuration < BUTTON_HOLD_THRESHOLD)
                {
                    _movementInputTapped = false;
                    _movementInputPressed = true;
                    _movementInputHeld = false;
                }
                else
                {
                    _movementInputTapped = false;
                    _movementInputPressed = false;
                    _movementInputHeld = true;
                }

                _inputReader._movementInputDuration += Time.deltaTime;
            }
            else
            {
                _inputReader._movementInputDuration = 0;
                _movementInputTapped = false;
                _movementInputPressed = false;
                _movementInputHeld = false;
            }
        }
    }

    // ========== GROUND CHECK ==========
    public class PlayerGroundCheck
    {
        private readonly CharacterController _controller;
        public readonly Transform _rearRayPos;
        public readonly Transform _frontRayPos;
        public readonly LayerMask _groundLayerMask;
        private readonly float _groundedOffset;

        private bool _isGrounded = true;
        private float _inclineAngle;

        public bool IsGrounded => _isGrounded;
        public float InclineAngle => _inclineAngle;

        public PlayerGroundCheck(CharacterController controller, Transform rearRayPos, Transform frontRayPos,
                                LayerMask groundLayerMask, float groundedOffset)
        {
            _controller = controller;
            _rearRayPos = rearRayPos;
            _frontRayPos = frontRayPos;
            _groundLayerMask = groundLayerMask;
            _groundedOffset = groundedOffset;
        }

        public void CheckGrounded()
        {
            Vector3 spherePosition = new Vector3(
                _controller.transform.position.x,
                _controller.transform.position.y - _groundedOffset,
                _controller.transform.position.z
            );
            _isGrounded = Physics.CheckSphere(spherePosition, _controller.radius, _groundLayerMask,
                                             QueryTriggerInteraction.Ignore);

            if (_isGrounded)
            {
                CalculateIncline();
            }
        }

        private void CalculateIncline()
        {
            float rayDistance = Mathf.Infinity;
            _rearRayPos.rotation = Quaternion.Euler(_controller.transform.rotation.x, 0, 0);
            _frontRayPos.rotation = Quaternion.Euler(_controller.transform.rotation.x, 0, 0);

            Physics.Raycast(_rearRayPos.position, _rearRayPos.TransformDirection(-Vector3.up),
                           out RaycastHit rearHit, rayDistance, _groundLayerMask);
            Physics.Raycast(_frontRayPos.position, _frontRayPos.TransformDirection(-Vector3.up),
                           out RaycastHit frontHit, rayDistance, _groundLayerMask);

            Vector3 hitDifference = frontHit.point - rearHit.point;
            float xPlaneLength = new Vector2(hitDifference.x, hitDifference.z).magnitude;

            _inclineAngle = Mathf.Lerp(_inclineAngle,
                                      Mathf.Atan2(hitDifference.y, xPlaneLength) * Mathf.Rad2Deg,
                                      20f * Time.deltaTime);
        }
    }

    // ========== GAIT CALCULATOR ==========
    public class PlayerGaitCalculator
    {
        private readonly float _walkSpeed;
        private readonly float _runSpeed;
        private readonly float _sprintSpeed;

        private GaitState _currentGait;

        public GaitState CurrentGait => _currentGait;

        public PlayerGaitCalculator(float walkSpeed, float runSpeed, float sprintSpeed)
        {
            _walkSpeed = walkSpeed;
            _runSpeed = runSpeed;
            _sprintSpeed = sprintSpeed;
        }

        public void CalculateGait(float speed2D)
        {
            float runThreshold = (_walkSpeed + _runSpeed) / 2;
            float sprintThreshold = (_runSpeed + _sprintSpeed) / 2;

            if (speed2D < 0.01)
            {
                _currentGait = GaitState.Idle;
            }
            else if (speed2D < runThreshold)
            {
                _currentGait = GaitState.Walk;
            }
            else if (speed2D < sprintThreshold)
            {
                _currentGait = GaitState.Run;
            }
            else
            {
                _currentGait = GaitState.Sprint;
            }
        }
    }

    // ========== JUMP SYSTEM ==========
    public class PlayerJumpSystem
    {
        private readonly float _jumpForce;
        private readonly float _gravityMultiplier;

        private float _fallStartTime;
        private float _fallingDuration;

        public float FallingDuration => _fallingDuration;

        public PlayerJumpSystem(float jumpForce, float gravityMultiplier)
        {
            _jumpForce = jumpForce;
            _gravityMultiplier = gravityMultiplier;
        }

        public Vector3 PerformJump(Vector3 currentVelocity)
        {
            return new Vector3(currentVelocity.x, _jumpForce, currentVelocity.z);
        }

        public void ResetFallingDuration()
        {
            _fallStartTime = Time.time;
            _fallingDuration = 0f;
        }

        public void UpdateFallingDuration()
        {
            _fallingDuration = Time.time - _fallStartTime;
        }
    }
}