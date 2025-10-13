using UnityEngine;

public class MonsterState_Moving : MonsterState
{
    int _roamCount;
    Vector3 _targetPosition;
    Vector3 _velocity;

    public MonsterState_Moving(MonsterControllerBase controller, StateMachine machine) : base(controller, machine) { }

    public override void AnimationTriggerEvent(MonsterControllerBase.AnimationTriggers trigger)
    {
    }

    public override void EnterState()
    {
        _roamCount = Random.Range(1, 4);
    }

    public override void ExitState()
    {
    }

    public override void Update()
    {
        if(_roamCount <= 0)
            m_stateMachine.ChangeState(m_monsterContext.GetMonsterState(MonsterControllerBase.MonsterStates.ATTACK));

        if (_targetPosition == Vector3.zero || Vector3.Distance(m_monsterContext.transform.position, _targetPosition) < 0.5)
        {
            _targetPosition = GameManager.Instance.PlayerObject.transform.position + (new Vector3(Random.Range(-1, 1), Random.Range(-1, 1), 0) * m_monsterContext.RoamRange);
            _velocity = (_targetPosition - m_monsterContext.transform.position).normalized * m_monsterContext.MoveSpeed;
            _roamCount--;
        }

        m_monsterContext.transform.position = m_monsterContext.transform.position + _velocity * Time.deltaTime;
    }
}
