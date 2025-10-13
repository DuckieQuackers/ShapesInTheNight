using System.Threading;
using UnityEngine;

public class MonsterState_Spawning : MonsterState
{
    float _timer = 1f;

    public MonsterState_Spawning(MonsterControllerBase controller, StateMachine machine) : base(controller, machine) { }

    public override void AnimationTriggerEvent(MonsterControllerBase.AnimationTriggers trigger)
    {
        //When spawning animation is finished, go to roaming state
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
        //Temporary until animations are implemented
        _timer -= Time.deltaTime;

        if (_timer < 0) 
            m_stateMachine.ChangeState(m_monsterContext.GetMonsterState(MonsterControllerBase.MonsterStates.ATTACK1));
    }
}

