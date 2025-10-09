using UnityEngine;
using UnityEngine.XR;

public class StateMachine
{
    BaseState _currentState;
    public BaseState CurrentState { get { return _currentState; } }

    public void Init(BaseState init_state)
    {
        _currentState = init_state;
        _currentState.EnterState();
    }

    public void ChangeState(BaseState new_state)
    {
        _currentState.ExitState();
        _currentState = new_state;
        _currentState.EnterState();
    }
}
