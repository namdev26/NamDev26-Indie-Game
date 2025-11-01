using UnityEngine;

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