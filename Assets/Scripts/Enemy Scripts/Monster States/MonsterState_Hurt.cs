using System.Threading;
using UnityEngine;

public class MonsterState_Hurt : MonsterState
{
    float _timer;

    public MonsterState_Hurt(MonsterControllerBase controller, StateMachine machine) : base(controller, machine) { }

    public override void AnimationTriggerEvent(MonsterControllerBase.AnimationTriggers trigger)
    {}

    public override void EnterState()
    {
        m_monsterContext.Animator.SetBool("Stunned", true);
        _timer = m_monsterContext.HitStunDuration;
    }

    public override void ExitState()
    {
        m_monsterContext.Animator.SetBool("Stunned", false);
    }

    public override void Update()
    {
        _timer -= Time.deltaTime;

        if( _timer < 0)
            m_stateMachine.ChangeState(m_monsterContext.GetMonsterState(MonsterControllerBase.MonsterStates.IDLE));
    }
}

