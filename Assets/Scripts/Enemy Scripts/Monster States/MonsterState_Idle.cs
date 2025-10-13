using System.Threading;
using UnityEngine;

public class MonsterState_Idle : MonsterState
{
    float _timer;

    public MonsterState_Idle(MonsterControllerBase controller, StateMachine machine) : base(controller, machine) { }

    public override void AnimationTriggerEvent(MonsterControllerBase.AnimationTriggers trigger)
    {
    }

    public override void EnterState()
    {
        _timer = m_monsterContext.IdlePauseDuration;
    }

    public override void ExitState()
    {
    }

    public override void Update()
    {
        _timer -= Time.deltaTime;

        if (_timer <= 0)
        {
            if(Random.value <= m_monsterContext.AggressionLevel)
                m_stateMachine.ChangeState(m_monsterContext.GetMonsterState(MonsterControllerBase.MonsterStates.ATTACK));
            else
                m_stateMachine.ChangeState(m_monsterContext.GetMonsterState(MonsterControllerBase.MonsterStates.MOVING));
        }
    }
}

