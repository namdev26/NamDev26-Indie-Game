public class PlayerGaitCalculator
{
    private readonly float _walkSpeed;
    private readonly float _runSpeed;
    private readonly float _sprintSpeed;

    private GaitState _currentGait;
    public GaitState CurrentGait => _currentGait;

    public PlayerGaitCalculator(float walkSpeed, float runSpeed, float sprintSpeed)
    {
        _walkSpeed = walkSpeed;
        _runSpeed = runSpeed;
        _sprintSpeed = sprintSpeed;
    }

    public void CalculateGait(float speed2D)
    {
        float runThreshold = (_walkSpeed + _runSpeed) / 2;
        float sprintThreshold = (_runSpeed + _sprintSpeed) / 2;

        if (speed2D < 0.01)
        {
            _currentGait = GaitState.Idle;
        }
        else if (speed2D < runThreshold)
        {
            _currentGait = GaitState.Walk;
        }
        else if (speed2D < sprintThreshold)
        {
            _currentGait = GaitState.Run;
        }
        else
        {
            _currentGait = GaitState.Sprint;
        }
    }
}