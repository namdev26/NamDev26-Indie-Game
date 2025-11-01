using UnityEngine;

public class PlayerGroundCheck
{
    private readonly CharacterController _controller;
    public readonly Transform _rearRayPos;
    public readonly Transform _frontRayPos;
    public readonly LayerMask _groundLayerMask;
    private readonly float _groundedOffset;

    private bool _isGrounded = true;
    private float _inclineAngle;

    public bool IsGrounded => _isGrounded;
    public float InclineAngle => _inclineAngle;

    public PlayerGroundCheck(CharacterController controller, Transform rearRayPos, Transform frontRayPos,
                            LayerMask groundLayerMask, float groundedOffset)
    {
        _controller = controller;
        _rearRayPos = rearRayPos;
        _frontRayPos = frontRayPos;
        _groundLayerMask = groundLayerMask;
        _groundedOffset = groundedOffset;
    }

    public void CheckGrounded()
    {
        Vector3 spherePosition = new Vector3(
            _controller.transform.position.x,
            _controller.transform.position.y - _groundedOffset,
            _controller.transform.position.z
        );
        _isGrounded = Physics.CheckSphere(spherePosition, _controller.radius, _groundLayerMask,
                                         QueryTriggerInteraction.Ignore);

        if (_isGrounded)
        {
            CalculateIncline();
        }
    }

    private void CalculateIncline()
    {
        float rayDistance = Mathf.Infinity;
        _rearRayPos.rotation = Quaternion.Euler(_controller.transform.rotation.x, 0, 0);
        _frontRayPos.rotation = Quaternion.Euler(_controller.transform.rotation.x, 0, 0);

        Physics.Raycast(_rearRayPos.position, _rearRayPos.TransformDirection(-Vector3.up),
                       out RaycastHit rearHit, rayDistance, _groundLayerMask);
        Physics.Raycast(_frontRayPos.position, _frontRayPos.TransformDirection(-Vector3.up),
                       out RaycastHit frontHit, rayDistance, _groundLayerMask);

        Vector3 hitDifference = frontHit.point - rearHit.point;
        float xPlaneLength = new Vector2(hitDifference.x, hitDifference.z).magnitude;

        _inclineAngle = Mathf.Lerp(_inclineAngle,
                                  Mathf.Atan2(hitDifference.y, xPlaneLength) * Mathf.Rad2Deg,
                                  20f * Time.deltaTime);
    }
}