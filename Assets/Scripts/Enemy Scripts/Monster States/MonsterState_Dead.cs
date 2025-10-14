using System.Threading;
using UnityEngine;

public class MonsterState_Dead : MonsterState
{
    public MonsterState_Dead(MonsterControllerBase controller, StateMachine machine) : base(controller, machine) { }

    public override void AnimationTriggerEvent(MonsterControllerBase.AnimationTriggers trigger)
    {
        //When spawning animation is finished, delete gameobject
    }

    public override void EnterState()
    {
        m_monsterContext.ToggleCollider(false);
        GameManager.Instance.AwardPoints(m_monsterContext.PointValue);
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

