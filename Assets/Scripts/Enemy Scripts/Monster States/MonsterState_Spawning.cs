using System.Threading;
using UnityEngine;

public class MonsterState_Spawning : MonsterState
{
    public MonsterState_Spawning(MonsterControllerBase controller, StateMachine machine) : base(controller, machine) { }

    public override void AnimationTriggerEvent(MonsterControllerBase.AnimationTriggers trigger)
    {
        if(trigger == MonsterControllerBase.AnimationTriggers.FINSHED_SPAWNING)
            m_stateMachine.ChangeState(m_monsterContext.GetMonsterState(MonsterControllerBase.MonsterStates.IDLE));
    }

    public override void EnterState()
    {
    }

    public override void ExitState()
    {
        m_monsterContext.ToggleCollider(true);
    }

    public override void Update()
    {
    }
}

