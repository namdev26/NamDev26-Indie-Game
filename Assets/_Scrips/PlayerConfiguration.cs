using UnityEngine;

namespace PlayerControllerSystem
{
    public class PlayerConfiguration
    {
        public float WalkSpeed { get; set; }
        public float RunSpeed { get; set; }
        public float SprintSpeed { get; set; }
        public float SpeedChangeDamping { get; set; }
        public float RotationSmoothing { get; set; }
        public bool AlwaysStrafe { get; set; }
        public float JumpForce { get; set; }
        public float GravityMultiplier { get; set; }
    }

    public class CapsuleConfiguration
    {
        public float StandingHeight { get; set; }
        public float StandingCentre { get; set; }
        public float CrouchingHeight { get; set; }
        public float CrouchingCentre { get; set; }
    }

    public enum PlayerStateType
    {
        Base,
        Locomotion,
        Jump,
        Fall,
        Crouch
    }

    public enum GaitState
    {
        Idle,
        Walk,
        Run,
        Sprint
    }
}