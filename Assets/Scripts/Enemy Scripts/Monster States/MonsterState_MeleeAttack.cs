using System.Threading;
using UnityEngine;

public class MonsterState_MeleeAttack : MonsterState
{
    MeleeMonsterController _meleeContext;
    Vector3 _targetPosition;
    Vector3 _velocity;

    public MonsterState_MeleeAttack(MonsterControllerBase controller, StateMachine machine) : base(controller, machine) 
    {
        _meleeContext = (MeleeMonsterController) controller;
    }

    public override void AnimationTriggerEvent(MonsterControllerBase.AnimationTriggers trigger)
    {
    }

    public override void EnterState()
    {
        m_monsterContext.Animator.SetBool("Attacking", true);
        m_monsterContext.SetSpeed(_meleeContext.ChargeSpeed);
        _targetPosition = GameManager.Instance.PlayerObject.transform.position;
        _velocity = (_targetPosition - m_monsterContext.transform.position).normalized * m_monsterContext.MoveSpeed;
        AudioManager.Instance.PlayAudioClip(m_monsterContext.AttackSounds, 1);
    }

    public override void ExitState()
    {
        m_monsterContext.Animator.SetBool("Attacking", false);
        m_monsterContext.SetSpeed(1f);
    }

    public override void Update()
    {
        if (Vector3.Distance(m_monsterContext.transform.position, _targetPosition) < 0.5)
            m_stateMachine.ChangeState(m_monsterContext.GetMonsterState(MonsterControllerBase.MonsterStates.IDLE));

        m_monsterContext.transform.position = m_monsterContext.transform.position + _velocity * Time.deltaTime;
    }
}

