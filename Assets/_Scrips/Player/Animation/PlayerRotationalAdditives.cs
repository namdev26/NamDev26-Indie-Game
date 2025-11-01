using UnityEngine;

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