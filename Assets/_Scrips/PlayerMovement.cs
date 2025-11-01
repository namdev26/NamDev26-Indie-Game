using UnityEngine;

namespace PlayerControllerSystem
{
    public class PlayerMovement
    {
        private readonly CharacterController _controller;
        private readonly CameraController _cameraController;
        private readonly PlayerConfiguration _config;

        private Vector3 _velocity;
        private Vector3 _targetVelocity;
        private Vector3 _moveDirection;
        private float _currentMaxSpeed;
        private float _targetMaxSpeed;
        private float _speed2D;

        private bool _isWalking;
        private bool _isSprinting;
        private bool _isGrounded = true;
        private bool _isCrouching;
        private bool _isStopped = true;
        private bool _isStarting;

        public Vector3 Velocity => _velocity;
        public Vector3 MoveDirection => _moveDirection;
        public float Speed2D => _speed2D;
        public bool IsStopped => _isStopped;
        public bool IsStarting => _isStarting;
        public bool IsWalking => _isWalking;
        public bool IsSprinting => _isSprinting;

        // Public for access from states
        public CameraController _cameraController_Public => _cameraController;
        public float _sprintSpeed_Public => _config.SprintSpeed;

        public PlayerMovement(CharacterController controller, CameraController cameraController, PlayerConfiguration config)
        {
            _controller = controller;
            _cameraController = cameraController;
            _config = config;
        }

        public void SetVelocity(Vector3 velocity)
        {
            _velocity = velocity;
        }

        public void SetGrounded(bool grounded)
        {
            _isGrounded = grounded;
        }

        public void SetCrouching(bool crouching)
        {
            _isCrouching = crouching;
        }

        public void ToggleWalk()
        {
            EnableWalk(!_isWalking);
        }

        public void EnableWalk(bool enable)
        {
            _isWalking = enable && _isGrounded && !_isSprinting;
        }

        public void ActivateSprint()
        {
            if (!_isCrouching)
            {
                EnableWalk(false);
                _isSprinting = true;
            }
        }

        public void DeactivateSprint()
        {
            _isSprinting = false;
        }

        public void CalculateMoveDirection(PlayerInputHandler inputHandler)
        {
            _moveDirection = (_cameraController.GetCameraForwardZeroedYNormalised() * inputHandler.MoveComposite.y)
                + (_cameraController.GetCameraRightZeroedYNormalised() * inputHandler.MoveComposite.x);

            if (!_isGrounded)
            {
                _targetMaxSpeed = _currentMaxSpeed;
            }
            else if (_isCrouching)
            {
                _targetMaxSpeed = _config.WalkSpeed;
            }
            else if (_isSprinting)
            {
                _targetMaxSpeed = _config.SprintSpeed;
            }
            else if (_isWalking)
            {
                _targetMaxSpeed = _config.WalkSpeed;
            }
            else
            {
                _targetMaxSpeed = _config.RunSpeed;
            }

            _currentMaxSpeed = Mathf.Lerp(_currentMaxSpeed, _targetMaxSpeed, 5f * Time.deltaTime);

            _targetVelocity.x = _moveDirection.x * _currentMaxSpeed;
            _targetVelocity.z = _moveDirection.z * _currentMaxSpeed;

            _velocity.z = Mathf.Lerp(_velocity.z, _targetVelocity.z, _config.SpeedChangeDamping * Time.deltaTime);
            _velocity.x = Mathf.Lerp(_velocity.x, _targetVelocity.x, _config.SpeedChangeDamping * Time.deltaTime);

            _speed2D = new Vector3(_velocity.x, 0f, _velocity.z).magnitude;
            _speed2D = Mathf.Round(_speed2D * 1000f) / 1000f;
        }

        public void Move()
        {
            _controller.Move(_velocity * Time.deltaTime);
        }

        public void ApplyGravity()
        {
            if (_velocity.y > Physics.gravity.y)
            {
                _velocity.y += Physics.gravity.y * _config.GravityMultiplier * Time.deltaTime;
            }
        }

        public void CheckIfStopped()
        {
            _isStopped = _moveDirection.magnitude == 0 && _speed2D < 0.5f;
        }

        public void SetStarting(bool starting)
        {
            _isStarting = starting;
        }

        public float GetNewDirectionDifferenceAngle(Transform playerTransform)
        {
            Vector3 playerForwardVector = playerTransform.forward;
            return playerForwardVector != _moveDirection
                ? Vector3.SignedAngle(playerForwardVector, _moveDirection, Vector3.up)
                : 0f;
        }
    }
}