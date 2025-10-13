using UnityEngine;

public abstract class MonsterState : BaseState
{
    protected MonsterControllerBase m_monsterContext;

    public MonsterState(MonsterControllerBase context, StateMachine machine)
    {
        m_monsterContext = context;
        m_stateMachine = machine;
    }

    public abstract void AnimationTriggerEvent(MonsterControllerBase.AnimationTriggers trigger);
}
