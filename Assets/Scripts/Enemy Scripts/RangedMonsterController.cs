using UnityEngine;

public class RangedMonsterController : MonsterControllerBase
{
    MonsterState_RangedAttack _attackState;
    [SerializeField] GameObject _orbAsset;
    [SerializeField] float _orbSpeed;

    protected override void Awake()
    {
        base.Awake();
        _attackState = new MonsterState_RangedAttack(this, m_stateMachine);
    }

    protected override void Start()
    {
        base.Start();

        m_stateList.Add(MonsterStates.ATTACK, _attackState);
    }
    public void SpawnOrb()
    {
        ProjectileScript dart = Instantiate(_orbAsset, transform.position, Quaternion.identity).GetComponent<ProjectileScript>();

        dart.Init(m_damage, (GameManager.Instance.PlayerObject.transform.position - transform.position).normalized * _orbSpeed);
    }
}
