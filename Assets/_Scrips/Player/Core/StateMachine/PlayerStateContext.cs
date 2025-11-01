using UnityEngine;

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