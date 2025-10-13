using Unity.VisualScripting;
using UnityEngine;

public class MeleeMonsterController : MonsterControllerBase
{
    MonsterState_MeleeAttack _attackState;

    protected override void Awake()
    {
        base.Awake();
        _attackState = new MonsterState_MeleeAttack(this, m_stateMachine);
    }

    protected override void Start()
    {
        base.Start();

        m_stateList.Add(MonsterStates.ATTACK1, _attackState);
    }
}
