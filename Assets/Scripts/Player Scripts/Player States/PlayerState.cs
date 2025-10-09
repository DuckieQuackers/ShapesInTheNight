using UnityEngine;

public abstract class PlayerState : BaseState
{
    protected PlayerController m_playerContext;

    protected PlayerState(PlayerController controller, StateMachine machine)
    {
        m_playerContext = controller;
        m_stateMachine = machine;
    }

    public abstract void AnimationTriggerEvent(PlayerController.AnimationTriggers trigger);
}
