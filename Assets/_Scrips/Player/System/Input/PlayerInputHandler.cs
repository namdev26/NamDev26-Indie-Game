using UnityEngine;

public class PlayerInputHandler
{
    public readonly InputRead _inputReader;
    private readonly CameraController _cameraController;

    private bool _movementInputTapped;
    private bool _movementInputPressed;
    private bool _movementInputHeld;
    private const float BUTTON_HOLD_THRESHOLD = 0.15f;

    public Vector2 MoveComposite => _inputReader._moveComposite;
    public bool MovementInputTapped => _movementInputTapped;
    public bool MovementInputPressed => _movementInputPressed;
    public bool MovementInputHeld => _movementInputHeld;

    public PlayerInputHandler(InputRead inputReader, CameraController cameraController)
    {
        _inputReader = inputReader;
        _cameraController = cameraController;
    }

    public void CalculateInput()
    {
        if (_inputReader._movementInputDetected)
        {
            if (_inputReader._movementInputDuration == 0)
            {
                _movementInputTapped = true;
            }
            else if (_inputReader._movementInputDuration > 0 &&
                    _inputReader._movementInputDuration < BUTTON_HOLD_THRESHOLD)
            {
                _movementInputTapped = false;
                _movementInputPressed = true;
                _movementInputHeld = false;
            }
            else
            {
                _movementInputTapped = false;
                _movementInputPressed = false;
                _movementInputHeld = true;
            }

            _inputReader._movementInputDuration += Time.deltaTime;
        }
        else
        {
            _inputReader._movementInputDuration = 0;
            _movementInputTapped = false;
            _movementInputPressed = false;
            _movementInputHeld = false;
        }
    }
}