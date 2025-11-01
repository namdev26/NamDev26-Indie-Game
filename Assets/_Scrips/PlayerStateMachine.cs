using System.Collections.Generic;
using UnityEngine;

namespace PlayerControllerSystem
{
    public class PlayerStateMachine
    {
        private Dictionary<PlayerStateType, IPlayerState> _states = new Dictionary<PlayerStateType, IPlayerState>();
        private IPlayerState _currentState;
        private PlayerStateType _currentStateType;

        public PlayerStateType CurrentStateType => _currentStateType;

        public void RegisterState(PlayerStateType type, IPlayerState state)
        {
            _states[type] = state;
        }

        public void ChangeState(PlayerStateType newStateType)
        {
            _currentState?.Exit();

            _currentStateType = newStateType;
            _currentState = _states[newStateType];
            _currentState?.Enter();
        }

        public void Update()
        {
            _currentState?.Update();
        }
    }

    public interface IPlayerState
    {
        void Enter();
        void Update();
        void Exit();
    }

    public class PlayerStateContext
    {
        public Transform Transform { get; set; }
        public CharacterController Controller { get; set; }
        public PlayerMovement Movement { get; set; }
        public PlayerRotation Rotation { get; set; }
        public PlayerAnimationController AnimationController { get; set; }
        public PlayerInputHandler InputHandler { get; set; }
        public PlayerGroundCheck GroundCheck { get; set; }
        public PlayerCrouchSystem CrouchSystem { get; set; }
        public PlayerJumpSystem JumpSystem { get; set; }
        public PlayerLockOnSystem LockOnSystem { get; set; }
        public PlayerGaitCalculator GaitCalculator { get; set; }
        public PlayerRotationalAdditives RotationalAdditives { get; set; }
        public PlayerStateMachine StateMachine { get; set; }
    }
}
