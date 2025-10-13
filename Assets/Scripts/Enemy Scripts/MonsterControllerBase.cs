using NUnit.Framework.Constraints;
using System.Collections.Generic;
using UnityEngine;
using static ShadowController;

public class MonsterControllerBase : MonoBehaviour, iDamage
{
    public enum AnimationTriggers { };
    public enum MonsterStates { SPAWNING, DEAD, ATTACK, MOVING, HURT, IDLE };

    protected Dictionary<MonsterStates, MonsterState> m_stateList = new Dictionary<MonsterStates, MonsterState>();
    protected StateMachine m_stateMachine;
    #region Monster states
    MonsterState_Spawning _spawnState;
    MonsterState_Hurt _hurtState;
    MonsterState_Moving _movingState;
    MonsterState_Dead _deadState;
    #endregion

    Collider2D _collider;

    [SerializeField] protected float m_maxHP;
    [SerializeField] protected float m_moveSpeed;
    [SerializeField] protected float m_hitStunDuration;
    [SerializeField] protected float m_roamRange;
    protected float m_currentHP;
    protected float m_currentSpeed;

    public float MoveSpeed { get { return m_moveSpeed; } }
    public float RoamRange { get { return m_roamRange; } }
    public float HitStunDuration { get { return m_hitStunDuration; } }

    protected virtual void Awake()
    {
        m_stateMachine = new StateMachine();
        _spawnState = new MonsterState_Spawning(this, m_stateMachine);
        _movingState = new MonsterState_Moving(this, m_stateMachine);
        _hurtState = new MonsterState_Hurt(this, m_stateMachine);
        _deadState = new MonsterState_Dead(this, m_stateMachine);
    }

    protected virtual void Start()
    {
        m_stateList.Add(MonsterStates.SPAWNING, _spawnState);
        m_stateList.Add(MonsterStates.MOVING, _movingState);
        m_stateList.Add(MonsterStates.HURT, _hurtState);
        m_stateList.Add(MonsterStates.DEAD, _deadState);
        m_stateMachine.Init(_spawnState);

        m_currentHP = m_maxHP;
    }

    void Update()
    {
        m_stateMachine.CurrentState.Update();
    }

    public MonsterState GetMonsterState(MonsterStates state)
    {
        return m_stateList[state];
    }

    public void TakeDamage(float damage)
    {
        m_currentHP -= damage;

        if (m_currentHP <= 0)
            m_stateMachine.ChangeState(_deadState);
    }

    public void ToggleCollider(bool setting)
    {
        _collider.enabled = setting;
    }

    public void Die()
    {
        Destroy(gameObject);
    }

    public void SetSpeed(float percent)
    {
        m_currentSpeed = m_moveSpeed * percent;
    }
}
