using Unity.VisualScripting;
using UnityEngine;

public class MeleeMonsterController : MonsterControllerBase
{
    MonsterState_MeleeAttack _attackState;
    [SerializeField] float _chargeSpeed;

    public float ChargeSpeed { get { return _chargeSpeed; } }

    protected override void Awake()
    {
        base.Awake();
        _attackState = new MonsterState_MeleeAttack(this, m_stateMachine);
    }

    protected override void Start()
    {
        base.Start();

        m_stateList.Add(MonsterStates.ATTACK, _attackState);
    }
}
