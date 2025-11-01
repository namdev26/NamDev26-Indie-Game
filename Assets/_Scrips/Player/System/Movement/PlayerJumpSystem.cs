using UnityEngine;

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