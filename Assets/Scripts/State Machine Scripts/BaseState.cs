using UnityEngine;

public abstract class BaseState
{
    protected StateMachine m_stateMachine;

    public abstract void EnterState();
    public abstract void ExitState();
    public abstract void Update();
}
