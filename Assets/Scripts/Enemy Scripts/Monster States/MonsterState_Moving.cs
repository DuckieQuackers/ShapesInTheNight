using UnityEngine;

public class MonsterState_Moving : MonsterState
{
    Vector3 _targetPosition;
    Vector3 _velocity;

    public MonsterState_Moving(MonsterControllerBase controller, StateMachine machine) : base(controller, machine) { }

    public override void AnimationTriggerEvent(MonsterControllerBase.AnimationTriggers trigger)
    {
    }

    public override void EnterState()
    {
        m_monsterContext.Animator.SetBool("Walking", true);
        _targetPosition = GameManager.Instance.PlayerObject.transform.position + (new Vector3(Random.Range(-1, 1), Random.Range(-1, 1), 0) * m_monsterContext.RoamRange);
        _velocity = (_targetPosition - m_monsterContext.transform.position).normalized * m_monsterContext.MoveSpeed;
    }

    public override void ExitState()
    {
        m_monsterContext.Animator.SetBool("Walking", false);
    }

    public override void Update()
    {
        if (_targetPosition == Vector3.zero || Vector3.Distance(m_monsterContext.transform.position, _targetPosition) < 0.5)
        {
            m_stateMachine.ChangeState(m_monsterContext.GetMonsterState(MonsterControllerBase.MonsterStates.IDLE));
        }

        m_monsterContext.transform.position = m_monsterContext.transform.position + _velocity * Time.deltaTime;
    }
}
