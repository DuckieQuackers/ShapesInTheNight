using System.Threading;
using UnityEngine;

public class MonsterState_RangedAttack : MonsterState
{
    RangedMonsterController _rangedContext;
    float timer;

    public MonsterState_RangedAttack(MonsterControllerBase controller, StateMachine machine) : base(controller, machine) 
    {
        _rangedContext = (RangedMonsterController) controller;
    }

    public override void AnimationTriggerEvent(MonsterControllerBase.AnimationTriggers trigger)
    {
    }

    public override void EnterState()
    {
        _rangedContext.SpawnOrb();
        
        //Temporary until animations are implemented
        timer = 1;
    }

    public override void ExitState()
    {

    }

    public override void Update()
    {
        //Temporary until animations are implemented
        timer -= Time.deltaTime;

        if (timer <= 0)
            m_stateMachine.ChangeState(m_monsterContext.GetMonsterState(MonsterControllerBase.MonsterStates.MOVING));
    }
}

