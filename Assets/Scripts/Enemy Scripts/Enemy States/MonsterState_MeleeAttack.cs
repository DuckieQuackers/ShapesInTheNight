using System.Threading;
using UnityEngine;

public class MonsterState_MeleeAttack : MonsterState
{
    public MonsterState_MeleeAttack(MonsterControllerBase controller, StateMachine machine) : base(controller, machine) { }

    public override void AnimationTriggerEvent(MonsterControllerBase.AnimationTriggers trigger)
    {
        //When spawning animation is finished, delete gameobject
    }

    public override void EnterState()
    {
        m_monsterContext.ToggleCollider(false);
    }

    public override void ExitState()
    {
    }

    public override void Update()
    {
        //Temporary until animations are impemented
        m_monsterContext.Die();
    }
}

