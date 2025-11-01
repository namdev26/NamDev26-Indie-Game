// ============================================================================
// FILE: PlayerAnimation.cs
// Chứa: Animation Controller, Animation Data, Rotational Additives
// ============================================================================

using UnityEngine;

namespace PlayerControllerSystem
{
    // ========== ANIMATION CONTROLLER ==========
    public class PlayerAnimationController
    {
        private readonly Animator _animator;

        // Animation Hashes
        private readonly int _movementInputTappedHash = Animator.StringToHash("MovementInputTapped");
        private readonly int _movementInputPressedHash = Animator.StringToHash("MovementInputPressed");
        private readonly int _movementInputHeldHash = Animator.StringToHash("MovementInputHeld");
        private readonly int _shuffleDirectionXHash = Animator.StringToHash("ShuffleDirectionX");
        private readonly int _shuffleDirectionZHash = Animator.StringToHash("ShuffleDirectionZ");
        private readonly int _moveSpeedHash = Animator.StringToHash("MoveSpeed");
        private readonly int _currentGaitHash = Animator.StringToHash("CurrentGait");
        private readonly int _isJumpingAnimHash = Animator.StringToHash("IsJumping");
        private readonly int _fallingDurationHash = Animator.StringToHash("FallingDuration");
        private readonly int _inclineAngleHash = Animator.StringToHash("InclineAngle");
        private readonly int _strafeDirectionXHash = Animator.StringToHash("StrafeDirectionX");
        private readonly int _strafeDirectionZHash = Animator.StringToHash("StrafeDirectionZ");
        private readonly int _forwardStrafeHash = Animator.StringToHash("ForwardStrafe");
        private readonly int _cameraRotationOffsetHash = Animator.StringToHash("CameraRotationOffset");
        private readonly int _isStrafingHash = Animator.StringToHash("IsStrafing");
        private readonly int _isTurningInPlaceHash = Animator.StringToHash("IsTurningInPlace");
        private readonly int _isCrouchingHash = Animator.StringToHash("IsCrouching");
        private readonly int _isWalkingHash = Animator.StringToHash("IsWalking");
        private readonly int _isStoppedHash = Animator.StringToHash("IsStopped");
        private readonly int _isStartingHash = Animator.StringToHash("IsStarting");
        private readonly int _isGroundedHash = Animator.StringToHash("IsGrounded");
        private readonly int _leanValueHash = Animator.StringToHash("LeanValue");
        private readonly int _headLookXHash = Animator.StringToHash("HeadLookX");
        private readonly int _headLookYHash = Animator.StringToHash("HeadLookY");
        private readonly int _bodyLookXHash = Animator.StringToHash("BodyLookX");
        private readonly int _bodyLookYHash = Animator.StringToHash("BodyLookY");
        private readonly int _locomotionStartDirectionHash = Animator.StringToHash("LocomotionStartDirection");

        public PlayerAnimationController(Animator animator)
        {
            _animator = animator;
        }

        public void UpdateAnimator(PlayerAnimationData data)
        {
            _animator.SetFloat(_leanValueHash, data.LeanValue);
            _animator.SetFloat(_headLookXHash, data.HeadLookX);
            _animator.SetFloat(_headLookYHash, data.HeadLookY);
            _animator.SetFloat(_bodyLookXHash, data.BodyLookX);
            _animator.SetFloat(_bodyLookYHash, data.BodyLookY);
            _animator.SetFloat(_isStrafingHash, data.IsStrafing ? 1.0f : 0.0f);
            _animator.SetFloat(_inclineAngleHash, data.InclineAngle);
            _animator.SetFloat(_moveSpeedHash, data.MoveSpeed);
            _animator.SetInteger(_currentGaitHash, (int)data.CurrentGait);
            _animator.SetFloat(_strafeDirectionXHash, data.StrafeDirectionX);
            _animator.SetFloat(_strafeDirectionZHash, data.StrafeDirectionZ);
            _animator.SetFloat(_forwardStrafeHash, data.ForwardStrafe);
            _animator.SetFloat(_cameraRotationOffsetHash, data.CameraRotationOffset);
            _animator.SetBool(_movementInputHeldHash, data.MovementInputHeld);
            _animator.SetBool(_movementInputPressedHash, data.MovementInputPressed);
            _animator.SetBool(_movementInputTappedHash, data.MovementInputTapped);
            _animator.SetFloat(_shuffleDirectionXHash, data.ShuffleDirectionX);
            _animator.SetFloat(_shuffleDirectionZHash, data.ShuffleDirectionZ);
            _animator.SetBool(_isTurningInPlaceHash, data.IsTurningInPlace);
            _animator.SetBool(_isCrouchingHash, data.IsCrouching);
            _animator.SetFloat(_fallingDurationHash, data.FallingDuration);
            _animator.SetBool(_isGroundedHash, data.IsGrounded);
            _animator.SetBool(_isWalkingHash, data.IsWalking);
            _animator.SetBool(_isStoppedHash, data.IsStopped);
            _animator.SetFloat(_locomotionStartDirectionHash, data.LocomotionStartDirection);
            _animator.SetBool(_isStartingHash, data.IsStarting);
        }

        public void SetJumping(bool jumping)
        {
            _animator.SetBool(_isJumpingAnimHash, jumping);
        }
    }

    // ========== ANIMATION DATA STRUCTURE ==========
    public struct PlayerAnimationData
    {
        public float LeanValue;
        public float HeadLookX;
        public float HeadLookY;
        public float BodyLookX;
        public float BodyLookY;
        public bool IsStrafing;
        public float InclineAngle;
        public float MoveSpeed;
        public GaitState CurrentGait;
        public float StrafeDirectionX;
        public float StrafeDirectionZ;
        public float ForwardStrafe;
        public float CameraRotationOffset;
        public bool MovementInputHeld;
        public bool MovementInputPressed;
        public bool MovementInputTapped;
        public float ShuffleDirectionX;
        public float ShuffleDirectionZ;
        public bool IsTurningInPlace;
        public bool IsCrouching;
        public float FallingDuration;
        public bool IsGrounded;
        public bool IsWalking;
        public bool IsStopped;
        public float LocomotionStartDirection;
        public bool IsStarting;
    }

    // ========== ROTATIONAL ADDITIVES ==========
    public class PlayerRotationalAdditives
    {
        private readonly Transform _transform;

        private Vector3 _currentRotation;
        private Vector3 _previousRotation;
        private float _rotationRate;
        private float _leanValue;
        private float _headLookX;
        private float _headLookY;
        private float _bodyLookX;
        private float _bodyLookY;

        public float LeanValue => _leanValue;
        public float HeadLookX => _headLookX;
        public float HeadLookY => _headLookY;
        public float BodyLookX => _bodyLookX;
        public float BodyLookY => _bodyLookY;

        public PlayerRotationalAdditives(Transform transform)
        {
            _transform = transform;
            _previousRotation = transform.forward;
        }

        public void Calculate(bool leansActivated, bool headLookActivated, bool bodyLookActivated,
                             CameraController cameraController, float speed2D, float sprintSpeed,
                             bool isTurningInPlace, float cameraRotationOffset)
        {
            if (headLookActivated || leansActivated || bodyLookActivated)
            {
                _currentRotation = _transform.forward;
                _rotationRate = _currentRotation != _previousRotation
                    ? Vector3.SignedAngle(_currentRotation, _previousRotation, Vector3.up) / Time.deltaTime * -1f
                    : 0f;
            }

            // Calculate lean
            if (leansActivated)
            {
                float maxRotationRate = 275.0f;
                float smoothness = 5f;
                float referenceValue = speed2D / sprintSpeed;
                _leanValue = CalculateSmoothedValue(_leanValue, _rotationRate, maxRotationRate,
                                                   smoothness, referenceValue, true);
            }
            else
            {
                _leanValue = Mathf.Lerp(_leanValue, 0f, 5f * Time.deltaTime);
            }

            // Calculate head look
            if (headLookActivated && isTurningInPlace)
            {
                _headLookX = Mathf.Lerp(_headLookX, cameraRotationOffset / 200, 5f * Time.deltaTime);
            }
            else if (headLookActivated)
            {
                float maxRotationRate = 275.0f;
                float smoothness = 5f;
                _headLookX = CalculateSmoothedValue(_headLookX, _rotationRate, maxRotationRate,
                                                   smoothness, _headLookX, false);
            }
            else
            {
                _headLookX = Mathf.Lerp(_headLookX, 0f, 5f * Time.deltaTime);
            }

            // Calculate body look
            if (bodyLookActivated)
            {
                float maxRotationRate = 275.0f;
                float smoothness = 5f;
                _bodyLookX = CalculateSmoothedValue(_bodyLookX, _rotationRate, maxRotationRate,
                                                   smoothness, _bodyLookX, false);
            }
            else
            {
                _bodyLookX = Mathf.Lerp(_bodyLookX, 0f, 5f * Time.deltaTime);
            }

            // Calculate Y axis looks based on camera tilt
            float cameraTilt = cameraController.GetCameraTiltX();
            cameraTilt = (cameraTilt > 180f ? cameraTilt - 360f : cameraTilt) / -180;
            cameraTilt = Mathf.Clamp(cameraTilt, -0.1f, 1.0f);
            _headLookY = cameraTilt;
            _bodyLookY = cameraTilt;

            _previousRotation = _currentRotation;
        }

        private float CalculateSmoothedValue(float mainVariable, float newValue, float maxRateChange,
                                            float smoothness, float referenceValue, bool isMultiplier)
        {
            float changeVariable = newValue / maxRateChange;
            changeVariable = Mathf.Clamp(changeVariable, -1.0f, 1.0f);

            if (isMultiplier)
            {
                changeVariable *= referenceValue;
            }

            if (!changeVariable.Equals(mainVariable))
            {
                changeVariable = Mathf.Lerp(mainVariable, changeVariable, smoothness * Time.deltaTime);
            }

            return changeVariable;
        }
    }
}