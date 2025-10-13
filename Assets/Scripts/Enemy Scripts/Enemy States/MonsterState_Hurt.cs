using System.Threading;
using UnityEngine;

public class MonsterState_Hurt : MonsterState
{
    float _timer = 0;

    public MonsterState_Hurt(MonsterControllerBase controller, StateMachine machine) : base(controller, machine) { }

    public override void AnimationTriggerEvent(MonsterControllerBase.AnimationTriggers trigger)
    {
        //When spawning animation is finished, return to attacking
    }

    public override void EnterState()
    {
        _timer = m_monsterContext.GetStunDuration();
    }

    public override void ExitState()
    {
    }

    public override void Update()
    {
        //Temporary until animations are impemented
        _timer -= Time.deltaTime;

        if( _timer < 0)
            m_stateMachine.ChangeState(m_monsterContext.GetMonsterState(MonsterControllerBase.MonsterStates.ATTACK1));
    }
}

