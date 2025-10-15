using System.Threading;
using UnityEngine;

public class MonsterState_Dead : MonsterState
{
    public MonsterState_Dead(MonsterControllerBase controller, StateMachine machine) : base(controller, machine) { }

    public override void AnimationTriggerEvent(MonsterControllerBase.AnimationTriggers trigger)
    {
        if(trigger == MonsterControllerBase.AnimationTriggers.FINISHED_DYING)
            m_monsterContext.Die();
    }

    public override void EnterState()
    {
        m_monsterContext.Animator.SetTrigger("Dead");
        m_monsterContext.ToggleCollider(false);
        GameManager.Instance.AwardPoints(m_monsterContext.PointValue);
    }

    public override void ExitState()
    {
    }

    public override void Update()
    {
    }
}

