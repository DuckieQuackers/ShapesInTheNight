using System.Threading;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class MonsterState_RangedAttack : MonsterState
{
    RangedMonsterController _rangedContext;

    public MonsterState_RangedAttack(MonsterControllerBase controller, StateMachine machine) : base(controller, machine) 
    {
        _rangedContext = (RangedMonsterController) controller;
    }

    public override void AnimationTriggerEvent(MonsterControllerBase.AnimationTriggers trigger)
    {
        if(trigger == MonsterControllerBase.AnimationTriggers.ATTACK_OVER)
            m_stateMachine.ChangeState(m_monsterContext.GetMonsterState(MonsterControllerBase.MonsterStates.IDLE));
    }

    public override void EnterState()
    {
        _rangedContext.SpawnOrb();
        AudioManager.Instance.PlayAudioClip(m_monsterContext.AttackSounds, 1);
        m_monsterContext.Animator.SetTrigger("Attack");
    }

    public override void ExitState()
    {

    }

    public override void Update()
    {
    }
}

