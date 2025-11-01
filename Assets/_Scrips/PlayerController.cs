using UnityEngine;
using PlayerControllerSystem;

public class PlayerController : MonoBehaviour
{
    #region External Components
    [Header("External Components")]
    [SerializeField] private CameraController _cameraController;
    [SerializeField] private InputRead _inputReader;
    [SerializeField] private Animator _animator;
    [SerializeField] private CharacterController _controller;
    #endregion

    #region Settings
    [Header("Player Locomotion")]
    [SerializeField] private bool _alwaysStrafe = true;
    [SerializeField] private float _walkSpeed = 1.4f;
    [SerializeField] private float _runSpeed = 2.5f;
    [SerializeField] private float _sprintSpeed = 7f;
    [SerializeField] private float _speedChangeDamping = 10f;
    [SerializeField] private float _rotationSmoothing = 10f;

    [Header("Capsule Values")]
    [SerializeField] private float _capsuleStandingHeight = 1.8f;
    [SerializeField] private float _capsuleStandingCentre = 0.93f;
    [SerializeField] private float _capsuleCrouchingHeight = 1.2f;
    [SerializeField] private float _capsuleCrouchingCentre = 0.6f;

    [Header("Grounded Settings")]
    [SerializeField] private Transform _rearRayPos;
    [SerializeField] private Transform _frontRayPos;
    [SerializeField] private LayerMask _groundLayerMask;
    [SerializeField] private float _groundedOffset = -0.14f;

    [Header("Jump Settings")]
    [SerializeField] private float _jumpForce = 10f;
    [SerializeField] private float _gravityMultiplier = 2f;
    #endregion

    // Core Systems
    private PlayerStateMachine _stateMachine;
    private PlayerMovement _movement;
    private PlayerAnimationController _animationController;
    private PlayerInputHandler _inputHandler;
    private PlayerRotation _rotation;
    private PlayerGroundCheck _groundCheck;
    private PlayerCrouchSystem _crouchSystem;
    private PlayerJumpSystem _jumpSystem;
    private PlayerLockOnSystem _lockOnSystem;
    private PlayerGaitCalculator _gaitCalculator;
    private PlayerRotationalAdditives _rotationalAdditives;

    private void Start()
    {
        InitializeSystems();
        SubscribeToInputEvents();
        _stateMachine.ChangeState(PlayerStateType.Locomotion);
    }

    private void InitializeSystems()
    {
        // Initialize all subsystems
        var config = new PlayerConfiguration
        {
            WalkSpeed = _walkSpeed,
            RunSpeed = _runSpeed,
            SprintSpeed = _sprintSpeed,
            SpeedChangeDamping = _speedChangeDamping,
            RotationSmoothing = _rotationSmoothing,
            AlwaysStrafe = _alwaysStrafe,
            JumpForce = _jumpForce,
            GravityMultiplier = _gravityMultiplier
        };

        _groundCheck = new PlayerGroundCheck(_controller, _rearRayPos, _frontRayPos, _groundLayerMask, _groundedOffset);
        _gaitCalculator = new PlayerGaitCalculator(_walkSpeed, _runSpeed, _sprintSpeed);
        _movement = new PlayerMovement(_controller, _cameraController, config);
        _rotation = new PlayerRotation(transform, _cameraController, config);
        _animationController = new PlayerAnimationController(_animator);
        _inputHandler = new PlayerInputHandler(_inputReader, _cameraController);

        var capsuleConfig = new CapsuleConfiguration
        {
            StandingHeight = _capsuleStandingHeight,
            StandingCentre = _capsuleStandingCentre,
            CrouchingHeight = _capsuleCrouchingHeight,
            CrouchingCentre = _capsuleCrouchingCentre
        };
        _crouchSystem = new PlayerCrouchSystem(_controller, capsuleConfig, _groundCheck);

        _jumpSystem = new PlayerJumpSystem(_jumpForce, _gravityMultiplier);
        _lockOnSystem = new PlayerLockOnSystem(transform, _cameraController);
        _rotationalAdditives = new PlayerRotationalAdditives(transform);

        // Create state machine and states
        _stateMachine = new PlayerStateMachine();

        var stateContext = new PlayerStateContext
        {
            Transform = transform,
            Controller = _controller,
            Movement = _movement,
            Rotation = _rotation,
            AnimationController = _animationController,
            InputHandler = _inputHandler,
            GroundCheck = _groundCheck,
            CrouchSystem = _crouchSystem,
            JumpSystem = _jumpSystem,
            LockOnSystem = _lockOnSystem,
            GaitCalculator = _gaitCalculator,
            RotationalAdditives = _rotationalAdditives,
            StateMachine = _stateMachine
        };

        _stateMachine.RegisterState(PlayerStateType.Locomotion, new LocomotionState(stateContext));
        _stateMachine.RegisterState(PlayerStateType.Jump, new JumpState(stateContext));
        _stateMachine.RegisterState(PlayerStateType.Fall, new FallState(stateContext));
        _stateMachine.RegisterState(PlayerStateType.Crouch, new CrouchState(stateContext));
    }

    private void SubscribeToInputEvents()
    {
        _inputReader.onLockOnToggled += _lockOnSystem.ToggleLockOn;
        _inputReader.onWalkToggled += _movement.ToggleWalk;
        _inputReader.onSprintActivated += OnSprintActivated;
        _inputReader.onSprintDeactivated += OnSprintDeactivated;
        _inputReader.onCrouchActivated += _crouchSystem.ActivateCrouch;
        _inputReader.onCrouchDeactivated += _crouchSystem.DeactivateCrouch;
        _inputReader.onAimActivated += () => _rotation.SetAiming(true);
        _inputReader.onAimDeactivated += () => _rotation.SetAiming(false);
    }

    private void OnSprintActivated()
    {
        _movement.ActivateSprint();
        _rotation.SetSprinting(true);
    }

    private void OnSprintDeactivated()
    {
        _movement.DeactivateSprint();
        _rotation.SetSprinting(false);
    }

    private void Update()
    {
        _stateMachine.Update();
    }

    // Public API for external systems
    public void AddTargetCandidate(GameObject target) => _lockOnSystem.AddTargetCandidate(target);
    public void RemoveTarget(GameObject target) => _lockOnSystem.RemoveTarget(target);
    public void ActivateSliding() => _crouchSystem.ActivateSliding();
    public void DeactivateSliding() => _crouchSystem.DeactivateSliding();

    private void OnDestroy()
    {
        _inputReader.onLockOnToggled -= _lockOnSystem.ToggleLockOn;
        _inputReader.onWalkToggled -= _movement.ToggleWalk;
        _inputReader.onSprintActivated -= OnSprintActivated;
        _inputReader.onSprintDeactivated -= OnSprintDeactivated;
        _inputReader.onCrouchActivated -= _crouchSystem.ActivateCrouch;
        _inputReader.onCrouchDeactivated -= _crouchSystem.DeactivateCrouch;
    }
}