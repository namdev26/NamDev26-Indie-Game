using System.Collections.Generic;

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

