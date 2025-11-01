using UnityEngine;

namespace PlayerControllerSystem
{
    public class PlayerRotation
    {
        private readonly Transform _transform;
        private readonly CameraController _cameraController;
        private readonly PlayerConfiguration _config;

        private bool _isStrafing;
        private bool _isTurningInPlace;
        private bool _isAiming;
        private bool _isLockedOn;
        private bool _isSprinting;
        private float _strafeAngle;
        private float _strafeDirectionX;
        private float _strafeDirectionZ;
        private float _shuffleDirectionX;
        private float _shuffleDirectionZ;
        private float _forwardStrafe = 1f;
        private float _cameraRotationOffset;

        private const float FORWARD_STRAFE_MIN_THRESHOLD = -55.0f;
        private const float FORWARD_STRAFE_MAX_THRESHOLD = 125.0f;
        private const float STRAFE_DIRECTION_DAMP_TIME = 20f;

        public bool IsStrafing => _isStrafing;
        public bool IsTurningInPlace => _isTurningInPlace;
        public float StrafeDirectionX => _strafeDirectionX;
        public float StrafeDirectionZ => _strafeDirectionZ;
        public float ShuffleDirectionX => _shuffleDirectionX;
        public float ShuffleDirectionZ => _shuffleDirectionZ;
        public float ForwardStrafe => _forwardStrafe;
        public float CameraRotationOffset => _cameraRotationOffset;

        public PlayerRotation(Transform transform, CameraController cameraController, PlayerConfiguration config)
        {
            _transform = transform;
            _cameraController = cameraController;
            _config = config;
            _isStrafing = config.AlwaysStrafe;
        }

        public void SetAiming(bool aiming)
        {
            _isAiming = aiming;
            _isStrafing = !_isSprinting && aiming;
        }

        public void SetLockedOn(bool lockedOn)
        {
            _isLockedOn = lockedOn;
            _isStrafing = lockedOn ? !_isSprinting : (_config.AlwaysStrafe || _isAiming);
        }

        public void SetSprinting(bool sprinting)
        {
            _isSprinting = sprinting;
            if (sprinting)
            {
                _isStrafing = false;
            }
            else
            {
                _isStrafing = _config.AlwaysStrafe || _isAiming || _isLockedOn;
            }
        }

        public void FaceMoveDirection(PlayerMovement movement)
        {
            Vector3 characterForward = new Vector3(_transform.forward.x, 0f, _transform.forward.z).normalized;
            Vector3 characterRight = new Vector3(_transform.right.x, 0f, _transform.right.z).normalized;
            Vector3 directionForward = new Vector3(movement.MoveDirection.x, 0f, movement.MoveDirection.z).normalized;

            Vector3 cameraForward = _cameraController.GetCameraForwardZeroedYNormalised();
            Quaternion strafingTargetRotation = Quaternion.LookRotation(cameraForward);

            _strafeAngle = characterForward != directionForward
                ? Vector3.SignedAngle(characterForward, directionForward, Vector3.up)
                : 0f;

            _isTurningInPlace = false;

            if (_isStrafing)
            {
                HandleStrafingRotation(movement, characterForward, characterRight, directionForward,
                                      cameraForward, strafingTargetRotation);
            }
            else
            {
                HandleNormalRotation(movement);
            }
        }

        private void HandleStrafingRotation(PlayerMovement movement, Vector3 characterForward,
                                           Vector3 characterRight, Vector3 directionForward,
                                           Vector3 cameraForward, Quaternion strafingTargetRotation)
        {
            if (movement.MoveDirection.magnitude > 0.01)
            {
                if (cameraForward != Vector3.zero)
                {
                    _shuffleDirectionZ = Vector3.Dot(characterForward, directionForward);
                    _shuffleDirectionX = Vector3.Dot(characterRight, directionForward);

                    UpdateStrafeDirection(
                        Vector3.Dot(characterForward, directionForward),
                        Vector3.Dot(characterRight, directionForward)
                    );

                    _cameraRotationOffset = Mathf.Lerp(_cameraRotationOffset, 0f,
                                                       _config.RotationSmoothing * Time.deltaTime);

                    float targetValue = _strafeAngle > FORWARD_STRAFE_MIN_THRESHOLD &&
                                       _strafeAngle < FORWARD_STRAFE_MAX_THRESHOLD ? 1f : 0f;

                    if (Mathf.Abs(_forwardStrafe - targetValue) <= 0.001f)
                    {
                        _forwardStrafe = targetValue;
                    }
                    else
                    {
                        float t = Mathf.Clamp01(STRAFE_DIRECTION_DAMP_TIME * Time.deltaTime);
                        _forwardStrafe = Mathf.SmoothStep(_forwardStrafe, targetValue, t);
                    }
                }

                _transform.rotation = Quaternion.Slerp(_transform.rotation, strafingTargetRotation,
                                                      _config.RotationSmoothing * Time.deltaTime);
            }
            else
            {
                HandleIdleStrafing(characterForward, cameraForward);
            }
        }

        private void HandleIdleStrafing(Vector3 characterForward, Vector3 cameraForward)
        {
            UpdateStrafeDirection(1f, 0f);

            float t = 20 * Time.deltaTime;
            float newOffset = 0f;

            if (characterForward != cameraForward)
            {
                newOffset = Vector3.SignedAngle(characterForward, cameraForward, Vector3.up);
            }

            _cameraRotationOffset = Mathf.Lerp(_cameraRotationOffset, newOffset, t);

            if (Mathf.Abs(_cameraRotationOffset) > 10)
            {
                _isTurningInPlace = true;
            }
        }

        private void HandleNormalRotation(PlayerMovement movement)
        {
            UpdateStrafeDirection(1f, 0f);
            _cameraRotationOffset = Mathf.Lerp(_cameraRotationOffset, 0f,
                                              _config.RotationSmoothing * Time.deltaTime);

            _shuffleDirectionZ = 1;
            _shuffleDirectionX = 0;

            Vector3 faceDirection = new Vector3(movement.Velocity.x, 0f, movement.Velocity.z);

            if (faceDirection == Vector3.zero)
            {
                return;
            }

            _transform.rotation = Quaternion.Slerp(
                _transform.rotation,
                Quaternion.LookRotation(faceDirection),
                _config.RotationSmoothing * Time.deltaTime
            );
        }

        private void UpdateStrafeDirection(float targetZ, float targetX)
        {
            _strafeDirectionZ = Mathf.Lerp(_strafeDirectionZ, targetZ, 5f * Time.deltaTime);
            _strafeDirectionX = Mathf.Lerp(_strafeDirectionX, targetX, 5f * Time.deltaTime);
            _strafeDirectionZ = Mathf.Round(_strafeDirectionZ * 1000f) / 1000f;
            _strafeDirectionX = Mathf.Round(_strafeDirectionX * 1000f) / 1000f;
        }
    }
}