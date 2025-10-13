using System.Threading;
using UnityEngine;

public class MonsterState_MeleeAttack : MonsterState
{
    Vector3 _targetPosition;
    Vector3 _velocity;

    public MonsterState_MeleeAttack(MonsterControllerBase controller, StateMachine machine) : base(controller, machine) { }

    public override void AnimationTriggerEvent(MonsterControllerBase.AnimationTriggers trigger)
    {
    }

    public override void EnterState()
    {
        m_monsterContext.SetSpeed(1.25f);
        _targetPosition = GameManager.Instance.PlayerObject.transform.position;
        _velocity = (_targetPosition - m_monsterContext.transform.position).normalized * m_monsterContext.MoveSpeed;
    }

    public override void ExitState()
    {
        m_monsterContext.SetSpeed(1f);
    }

    public override void Update()
    {
        if (Vector3.Distance(m_monsterContext.transform.position, _targetPosition) < 0.5)
            m_stateMachine.ChangeState(m_monsterContext.GetMonsterState(MonsterControllerBase.MonsterStates.MOVING));

        m_monsterContext.transform.position = m_monsterContext.transform.position + _velocity * Time.deltaTime;
    }
}

