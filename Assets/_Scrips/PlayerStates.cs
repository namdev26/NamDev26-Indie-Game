// ============================================================================
// FILE: PlayerStates.cs
// Ch?a: LocomotionState, JumpState, FallState, CrouchState
// ============================================================================

using UnityEngine;

namespace PlayerControllerSystem
{
    // ==================== LOCOMOTION STATE ====================
    public class LocomotionState : IPlayerState
    {
        private readonly PlayerStateContext _context;
        private float _locomotionStartTimer;
        private float _locomotionStartDirection;
        private float _leanDelay;
        private float _headLookDelay;
        private float _bodyLookDelay;

        public LocomotionState(PlayerStateContext context)
        {
            _context = context;
        }

        public void Enter()
        {
            _context.InputHandler._inputReader.onJumpPerformed += OnJumpRequested;
        }

        public void Update()
        {
            _context.LockOnSystem.UpdateBestTarget();
            _context.GroundCheck.CheckGrounded();

            if (!_context.GroundCheck.IsGrounded)
            {
                _context.StateMachine.ChangeState(PlayerStateType.Fall);
                return;
            }

            if (_context.CrouchSystem.IsCrouching)
            {
                _context.StateMachine.ChangeState(PlayerStateType.Crouch);
                return;
            }

            CheckEnableTurns();
            CheckEnableLean();

            bool enableLean = _leanDelay == 0.0f && !_context.Movement.IsStarting;
            bool enableHeadTurn = _headLookDelay == 0.0f && !_context.Movement.IsStarting;
            bool enableBodyTurn = _bodyLookDelay == 0.0f &&
                                 !(_context.Movement.IsStarting || _context.Rotation.IsTurningInPlace);

            _context.RotationalAdditives.Calculate(enableLean, enableHeadTurn, enableBodyTurn,
                _context.Movement._cameraController_Public, _context.Movement.Speed2D,
                _context.Movement._sprintSpeed_Public, _context.Rotation.IsTurningInPlace,
                _context.Rotation.CameraRotationOffset);

            _context.InputHandler.CalculateInput();
            _context.Movement.CalculateMoveDirection(_context.InputHandler);
            _context.GaitCalculator.CalculateGait(_context.Movement.Speed2D);

            CheckIfStarting();
            _context.Movement.CheckIfStopped();
            _context.Rotation.FaceMoveDirection(_context.Movement);
            _context.Movement.Move();
            _context.LockOnSystem.UpdateLockOnPosition();

            UpdateAnimator();
        }

        public void Exit()
        {
            _context.InputHandler._inputReader.onJumpPerformed -= OnJumpRequested;
        }

        private void OnJumpRequested()
        {
            _context.StateMachine.ChangeState(PlayerStateType.Jump);
        }

        private void CheckEnableTurns()
        {
            _headLookDelay = DecreaseDelayTimer(_headLookDelay);
            _bodyLookDelay = DecreaseDelayTimer(_bodyLookDelay);
        }

        private void CheckEnableLean()
        {
            _leanDelay = DecreaseDelayTimer(_leanDelay);
        }

        private void CheckIfStarting()
        {
            _locomotionStartTimer = DecreaseDelayTimer(_locomotionStartTimer);

            bool isStartingCheck = false;

            if (_locomotionStartTimer <= 0.0f)
            {
                if (_context.Movement.MoveDirection.magnitude > 0.01 &&
                    _context.Movement.Speed2D < 1 &&
                    !_context.Rotation.IsStrafing)
                {
                    isStartingCheck = true;
                }

                if (isStartingCheck && !_context.Movement.IsStarting)
                {
                    _locomotionStartDirection = _context.Movement.GetNewDirectionDifferenceAngle(_context.Transform);

                    float delayTime = 0.2f;
                    _leanDelay = delayTime;
                    _headLookDelay = delayTime;
                    _bodyLookDelay = delayTime;
                    _locomotionStartTimer = delayTime;
                }
            }
            else
            {
                isStartingCheck = true;
            }

            _context.Movement.SetStarting(isStartingCheck);
        }

        private float DecreaseDelayTimer(float timeVariable)
        {
            if (timeVariable > 0.0f)
            {
                timeVariable -= Time.deltaTime;
                timeVariable = Mathf.Clamp(timeVariable, 0.0f, 1.0f);
            }
            return timeVariable;
        }

        private void UpdateAnimator()
        {
            var animData = new PlayerAnimationData
            {
                LeanValue = _context.RotationalAdditives.LeanValue,
                HeadLookX = _context.RotationalAdditives.HeadLookX,
                HeadLookY = _context.RotationalAdditives.HeadLookY,
                BodyLookX = _context.RotationalAdditives.BodyLookX,
                BodyLookY = _context.RotationalAdditives.BodyLookY,
                IsStrafing = _context.Rotation.IsStrafing,
                InclineAngle = _context.GroundCheck.InclineAngle,
                MoveSpeed = _context.Movement.Speed2D,
                CurrentGait = _context.GaitCalculator.CurrentGait,
                StrafeDirectionX = _context.Rotation.StrafeDirectionX,
                StrafeDirectionZ = _context.Rotation.StrafeDirectionZ,
                ForwardStrafe = _context.Rotation.ForwardStrafe,
                CameraRotationOffset = _context.Rotation.CameraRotationOffset,
                MovementInputHeld = _context.InputHandler.MovementInputHeld,
                MovementInputPressed = _context.InputHandler.MovementInputPressed,
                MovementInputTapped = _context.InputHandler.MovementInputTapped,
                ShuffleDirectionX = _context.Rotation.ShuffleDirectionX,
                ShuffleDirectionZ = _context.Rotation.ShuffleDirectionZ,
                IsTurningInPlace = _context.Rotation.IsTurningInPlace,
                IsCrouching = _context.CrouchSystem.IsCrouching,
                FallingDuration = _context.JumpSystem.FallingDuration,
                IsGrounded = _context.GroundCheck.IsGrounded,
                IsWalking = _context.Movement.IsWalking,
                IsStopped = _context.Movement.IsStopped,
                LocomotionStartDirection = _locomotionStartDirection,
                IsStarting = _context.Movement.IsStarting
            };

            _context.AnimationController.UpdateAnimator(animData);
        }
    }

    // ==================== JUMP STATE ====================
    public class JumpState : IPlayerState
    {
        private readonly PlayerStateContext _context;

        public JumpState(PlayerStateContext context)
        {
            _context = context;
        }

        public void Enter()
        {
            _context.AnimationController.SetJumping(true);
            _context.CrouchSystem.DeactivateSliding();

            Vector3 jumpVelocity = _context.JumpSystem.PerformJump(_context.Movement.Velocity);
            _context.Movement.SetVelocity(jumpVelocity);
        }

        public void Update()
        {
            _context.LockOnSystem.UpdateBestTarget();
            _context.Movement.ApplyGravity();

            if (_context.Movement.Velocity.y <= 0f)
            {
                _context.AnimationController.SetJumping(false);
                _context.StateMachine.ChangeState(PlayerStateType.Fall);
                return;
            }

            _context.GroundCheck.CheckGrounded();
            _context.RotationalAdditives.Calculate(false, true, true,
                _context.Movement._cameraController_Public, _context.Movement.Speed2D,
                _context.Movement._sprintSpeed_Public, _context.Rotation.IsTurningInPlace,
                _context.Rotation.CameraRotationOffset);

            _context.InputHandler.CalculateInput();
            _context.Movement.CalculateMoveDirection(_context.InputHandler);
            _context.GaitCalculator.CalculateGait(_context.Movement.Speed2D);
            _context.Rotation.FaceMoveDirection(_context.Movement);
            _context.Movement.Move();
            _context.LockOnSystem.UpdateLockOnPosition();

            UpdateAnimator();
        }

        public void Exit()
        {
            _context.AnimationController.SetJumping(false);
        }

        private void UpdateAnimator()
        {
            var animData = new PlayerAnimationData
            {
                LeanValue = _context.RotationalAdditives.LeanValue,
                HeadLookX = _context.RotationalAdditives.HeadLookX,
                HeadLookY = _context.RotationalAdditives.HeadLookY,
                BodyLookX = _context.RotationalAdditives.BodyLookX,
                BodyLookY = _context.RotationalAdditives.BodyLookY,
                IsStrafing = _context.Rotation.IsStrafing,
                InclineAngle = _context.GroundCheck.InclineAngle,
                MoveSpeed = _context.Movement.Speed2D,
                CurrentGait = _context.GaitCalculator.CurrentGait,
                StrafeDirectionX = _context.Rotation.StrafeDirectionX,
                StrafeDirectionZ = _context.Rotation.StrafeDirectionZ,
                ForwardStrafe = _context.Rotation.ForwardStrafe,
                CameraRotationOffset = _context.Rotation.CameraRotationOffset,
                MovementInputHeld = _context.InputHandler.MovementInputHeld,
                MovementInputPressed = _context.InputHandler.MovementInputPressed,
                MovementInputTapped = _context.InputHandler.MovementInputTapped,
                ShuffleDirectionX = _context.Rotation.ShuffleDirectionX,
                ShuffleDirectionZ = _context.Rotation.ShuffleDirectionZ,
                IsTurningInPlace = _context.Rotation.IsTurningInPlace,
                IsCrouching = _context.CrouchSystem.IsCrouching,
                FallingDuration = _context.JumpSystem.FallingDuration,
                IsGrounded = _context.GroundCheck.IsGrounded,
                IsWalking = _context.Movement.IsWalking,
                IsStopped = _context.Movement.IsStopped,
                LocomotionStartDirection = 0f,
                IsStarting = _context.Movement.IsStarting
            };

            _context.AnimationController.UpdateAnimator(animData);
        }
    }

    // ==================== FALL STATE ====================
    public class FallState : IPlayerState
    {
        private readonly PlayerStateContext _context;

        public FallState(PlayerStateContext context)
        {
            _context = context;
        }

        public void Enter()
        {
            _context.JumpSystem.ResetFallingDuration();
            Vector3 velocity = _context.Movement.Velocity;
            velocity.y = 0f;
            _context.Movement.SetVelocity(velocity);
            _context.CrouchSystem.DeactivateCrouch();
            _context.CrouchSystem.DeactivateSliding();
        }

        public void Update()
        {
            _context.LockOnSystem.UpdateBestTarget();
            _context.GroundCheck.CheckGrounded();

            _context.RotationalAdditives.Calculate(false, true, true,
                _context.Movement._cameraController_Public, _context.Movement.Speed2D,
                _context.Movement._sprintSpeed_Public, _context.Rotation.IsTurningInPlace,
                _context.Rotation.CameraRotationOffset);

            _context.InputHandler.CalculateInput();
            _context.Movement.CalculateMoveDirection(_context.InputHandler);
            _context.GaitCalculator.CalculateGait(_context.Movement.Speed2D);
            _context.Rotation.FaceMoveDirection(_context.Movement);
            _context.Movement.ApplyGravity();
            _context.Movement.Move();
            _context.LockOnSystem.UpdateLockOnPosition();

            if (_context.Controller.isGrounded)
            {
                _context.StateMachine.ChangeState(PlayerStateType.Locomotion);
                return;
            }

            _context.JumpSystem.UpdateFallingDuration();
            UpdateAnimator();
        }

        public void Exit()
        {
        }

        private void UpdateAnimator()
        {
            var animData = new PlayerAnimationData
            {
                LeanValue = _context.RotationalAdditives.LeanValue,
                HeadLookX = _context.RotationalAdditives.HeadLookX,
                HeadLookY = _context.RotationalAdditives.HeadLookY,
                BodyLookX = _context.RotationalAdditives.BodyLookX,
                BodyLookY = _context.RotationalAdditives.BodyLookY,
                IsStrafing = _context.Rotation.IsStrafing,
                InclineAngle = _context.GroundCheck.InclineAngle,
                MoveSpeed = _context.Movement.Speed2D,
                CurrentGait = _context.GaitCalculator.CurrentGait,
                StrafeDirectionX = _context.Rotation.StrafeDirectionX,
                StrafeDirectionZ = _context.Rotation.StrafeDirectionZ,
                ForwardStrafe = _context.Rotation.ForwardStrafe,
                CameraRotationOffset = _context.Rotation.CameraRotationOffset,
                MovementInputHeld = _context.InputHandler.MovementInputHeld,
                MovementInputPressed = _context.InputHandler.MovementInputPressed,
                MovementInputTapped = _context.InputHandler.MovementInputTapped,
                ShuffleDirectionX = _context.Rotation.ShuffleDirectionX,
                ShuffleDirectionZ = _context.Rotation.ShuffleDirectionZ,
                IsTurningInPlace = _context.Rotation.IsTurningInPlace,
                IsCrouching = _context.CrouchSystem.IsCrouching,
                FallingDuration = _context.JumpSystem.FallingDuration,
                IsGrounded = _context.GroundCheck.IsGrounded,
                IsWalking = _context.Movement.IsWalking,
                IsStopped = _context.Movement.IsStopped,
                LocomotionStartDirection = 0f,
                IsStarting = _context.Movement.IsStarting
            };

            _context.AnimationController.UpdateAnimator(animData);
        }
    }

    // ==================== CROUCH STATE ====================
    public class CrouchState : IPlayerState
    {
        private readonly PlayerStateContext _context;
        private float _leanDelay;
        private float _headLookDelay;
        private float _bodyLookDelay;
        private float _locomotionStartTimer;
        private float _locomotionStartDirection;

        public CrouchState(PlayerStateContext context)
        {
            _context = context;
        }

        public void Enter()
        {
            _context.InputHandler._inputReader.onJumpPerformed += OnJumpRequested;
        }

        public void Update()
        {
            _context.LockOnSystem.UpdateBestTarget();
            _context.GroundCheck.CheckGrounded();

            if (!_context.GroundCheck.IsGrounded)
            {
                _context.CrouchSystem.DeactivateCrouch();
                _context.CrouchSystem.ForceCrouchOff();
                _context.StateMachine.ChangeState(PlayerStateType.Fall);
                return;
            }

            _context.CrouchSystem.CheckCeilingHeight(_context.Transform,
                _context.GroundCheck._frontRayPos, _context.GroundCheck._groundLayerMask);

            if (!_context.CrouchSystem.CrouchKeyPressed && _context.CrouchSystem.CanStandUp())
            {
                _context.CrouchSystem.DeactivateCrouch();
                _context.StateMachine.ChangeState(PlayerStateType.Locomotion);
                return;
            }

            if (!_context.CrouchSystem.IsCrouching)
            {
                _context.CrouchSystem.ForceCrouchOff();
                _context.StateMachine.ChangeState(PlayerStateType.Locomotion);
                return;
            }

            CheckEnableTurns();
            CheckEnableLean();

            bool enableLean = false;
            bool enableHeadTurn = _headLookDelay == 0.0f && !_context.Movement.IsStarting;
            bool enableBodyTurn = false;

            _context.RotationalAdditives.Calculate(enableLean, enableHeadTurn, enableBodyTurn,
                _context.Movement._cameraController_Public, _context.Movement.Speed2D,
                _context.Movement._sprintSpeed_Public, _context.Rotation.IsTurningInPlace,
                _context.Rotation.CameraRotationOffset);

            _context.InputHandler.CalculateInput();
            _context.Movement.CalculateMoveDirection(_context.InputHandler);
            _context.GaitCalculator.CalculateGait(_context.Movement.Speed2D);

            CheckIfStarting();
            _context.Movement.CheckIfStopped();
            _context.Rotation.FaceMoveDirection(_context.Movement);
            _context.Movement.Move();
            _context.LockOnSystem.UpdateLockOnPosition();

            UpdateAnimator();
        }

        public void Exit()
        {
            _context.InputHandler._inputReader.onJumpPerformed -= OnJumpRequested;
        }

        private void OnJumpRequested()
        {
            if (_context.CrouchSystem.CanStandUp())
            {
                _context.CrouchSystem.DeactivateCrouch();
                _context.StateMachine.ChangeState(PlayerStateType.Jump);
            }
        }

        private void CheckEnableTurns()
        {
            _headLookDelay = DecreaseDelayTimer(_headLookDelay);
            _bodyLookDelay = DecreaseDelayTimer(_bodyLookDelay);
        }

        private void CheckEnableLean()
        {
            _leanDelay = DecreaseDelayTimer(_leanDelay);
        }

        private void CheckIfStarting()
        {
            _locomotionStartTimer = DecreaseDelayTimer(_locomotionStartTimer);

            bool isStartingCheck = false;

            if (_locomotionStartTimer <= 0.0f)
            {
                if (_context.Movement.MoveDirection.magnitude > 0.01 &&
                    _context.Movement.Speed2D < 1 &&
                    !_context.Rotation.IsStrafing)
                {
                    isStartingCheck = true;
                }

                if (isStartingCheck && !_context.Movement.IsStarting)
                {
                    _locomotionStartDirection = _context.Movement.GetNewDirectionDifferenceAngle(_context.Transform);

                    float delayTime = 0.2f;
                    _leanDelay = delayTime;
                    _headLookDelay = delayTime;
                    _bodyLookDelay = delayTime;
                    _locomotionStartTimer = delayTime;
                }
            }
            else
            {
                isStartingCheck = true;
            }

            _context.Movement.SetStarting(isStartingCheck);
        }

        private float DecreaseDelayTimer(float timeVariable)
        {
            if (timeVariable > 0.0f)
            {
                timeVariable -= Time.deltaTime;
                timeVariable = Mathf.Clamp(timeVariable, 0.0f, 1.0f);
            }
            return timeVariable;
        }

        private void UpdateAnimator()
        {
            var animData = new PlayerAnimationData
            {
                LeanValue = _context.RotationalAdditives.LeanValue,
                HeadLookX = _context.RotationalAdditives.HeadLookX,
                HeadLookY = _context.RotationalAdditives.HeadLookY,
                BodyLookX = _context.RotationalAdditives.BodyLookX,
                BodyLookY = _context.RotationalAdditives.BodyLookY,
                IsStrafing = _context.Rotation.IsStrafing,
                InclineAngle = _context.GroundCheck.InclineAngle,
                MoveSpeed = _context.Movement.Speed2D,
                CurrentGait = _context.GaitCalculator.CurrentGait,
                StrafeDirectionX = _context.Rotation.StrafeDirectionX,
                StrafeDirectionZ = _context.Rotation.StrafeDirectionZ,
                ForwardStrafe = _context.Rotation.ForwardStrafe,
                CameraRotationOffset = _context.Rotation.CameraRotationOffset,
                MovementInputHeld = _context.InputHandler.MovementInputHeld,
                MovementInputPressed = _context.InputHandler.MovementInputPressed,
                MovementInputTapped = _context.InputHandler.MovementInputTapped,
                ShuffleDirectionX = _context.Rotation.ShuffleDirectionX,
                ShuffleDirectionZ = _context.Rotation.ShuffleDirectionZ,
                IsTurningInPlace = _context.Rotation.IsTurningInPlace,
                IsCrouching = _context.CrouchSystem.IsCrouching,
                FallingDuration = _context.JumpSystem.FallingDuration,
                IsGrounded = _context.GroundCheck.IsGrounded,
                IsWalking = _context.Movement.IsWalking,
                IsStopped = _context.Movement.IsStopped,
                LocomotionStartDirection = _locomotionStartDirection,
                IsStarting = _context.Movement.IsStarting
            };

            _context.AnimationController.UpdateAnimator(animData);
        }
    }
}