using UnityEngine;

public abstract class ShadowState : BaseState
{
    protected ShadowController m_shadowContext;

    public ShadowState(ShadowController controller, StateMachine machine)
    {
        m_shadowContext = controller;
        m_stateMachine = machine;
    }

    public abstract void AnimationTriggerEvent(ShadowController.AnimationTriggers trigger);
}
