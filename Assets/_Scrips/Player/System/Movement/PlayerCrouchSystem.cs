using UnityEngine;

// ========== CROUCH SYSTEM ==========
public class PlayerCrouchSystem
{
    private readonly CharacterController _controller;
    private readonly CapsuleConfiguration _config;
    private readonly PlayerGroundCheck _groundCheck;

    private bool _isCrouching;
    private bool _crouchKeyPressed;
    private bool _isSliding;
    private bool _cannotStandUp;

    public bool IsCrouching => _isCrouching;
    public bool CrouchKeyPressed => _crouchKeyPressed;
    public bool IsSliding => _isSliding;

    public PlayerCrouchSystem(CharacterController controller, CapsuleConfiguration config,
                             PlayerGroundCheck groundCheck)
    {
        _controller = controller;
        _config = config;
        _groundCheck = groundCheck;
    }

    public void ActivateCrouch()
    {
        _crouchKeyPressed = true;

        if (_groundCheck.IsGrounded)
        {
            SetCapsuleSize(true);
            _isCrouching = true;
        }
    }

    public void DeactivateCrouch()
    {
        _crouchKeyPressed = false;

        if (!_cannotStandUp && !_isSliding)
        {
            SetCapsuleSize(false);
            _isCrouching = false;
        }
    }

    public void ForceCrouchOff()
    {
        SetCapsuleSize(false);
        _isCrouching = false;
    }

    public void ActivateSliding()
    {
        _isSliding = true;
    }

    public void DeactivateSliding()
    {
        _isSliding = false;
    }

    private void SetCapsuleSize(bool crouching)
    {
        if (crouching)
        {
            _controller.center = new Vector3(0f, _config.CrouchingCentre, 0f);
            _controller.height = _config.CrouchingHeight;
        }
        else
        {
            _controller.center = new Vector3(0f, _config.StandingCentre, 0f);
            _controller.height = _config.StandingHeight;
        }
    }

    public void CheckCeilingHeight(Transform transform, Transform frontRayPos, LayerMask groundLayerMask)
    {
        float rayDistance = Mathf.Infinity;
        float minimumStandingHeight = _config.StandingHeight - frontRayPos.localPosition.y;

        Vector3 midpoint = new Vector3(transform.position.x,
                                       transform.position.y + frontRayPos.localPosition.y,
                                       transform.position.z);

        if (Physics.Raycast(midpoint, transform.TransformDirection(Vector3.up),
                          out RaycastHit ceilingHit, rayDistance, groundLayerMask))
        {
            _cannotStandUp = ceilingHit.distance < minimumStandingHeight;
        }
        else
        {
            _cannotStandUp = false;
        }
    }

    public bool CanStandUp()
    {
        return !_cannotStandUp;
    }
}