using NUnit.Framework.Constraints;
using System.Collections.Generic;
using UnityEngine;
using static ShadowController;

public class MonsterControllerBase : MonoBehaviour, iDamage
{
    public enum AnimationTriggers { FINSHED_SPAWNING, ATTACK_OVER, FINISHED_DYING };
    public enum MonsterStates { SPAWNING, DEAD, ATTACK, MOVING, HURT, IDLE };

    protected Dictionary<MonsterStates, MonsterState> m_stateList = new Dictionary<MonsterStates, MonsterState>();
    protected StateMachine m_stateMachine;
    #region Monster states
    MonsterState_Spawning _spawnState;
    MonsterState_Hurt _hurtState;
    MonsterState_Idle _idleState;
    MonsterState_Moving _movingState;
    MonsterState_Dead _deadState;
    #endregion

    Collider2D _collider;
    Animator _animator;

    [SerializeField] protected float m_damage;
    [SerializeField] float _maxHP;
    [SerializeField] float _moveSpeed;
    [SerializeField] float _hitStunDuration;
    [SerializeField] float _idlePauseDuration;
    [SerializeField] float _roamRange;
    [SerializeField] float _aggressionLevel;
    [SerializeField] float _pointValue;
    [SerializeField] List<AudioClip> _spawnSounds;
    [SerializeField] List<AudioClip> _hurtSounds;
    [SerializeField] List<AudioClip> _attackSounds;
    [SerializeField] List<AudioClip> _deadSounds;
    protected float m_currentHP;
    protected float m_currentSpeed;
    bool _damageable;

    public float MoveSpeed { get { return _moveSpeed; } }
    public float PointValue { get { return _pointValue; } }
    public float RoamRange { get { return _roamRange; } }
    public float HitStunDuration { get { return _hitStunDuration; } }
    public float IdlePauseDuration { get { return _idlePauseDuration; } }
    public float AggressionLevel { get { return _aggressionLevel; } }
    public Animator Animator { get { return _animator; } }
    public List<AudioClip> AttackSounds { get { return _attackSounds; } }
    public List<AudioClip> SpawningSounds { get { return _spawnSounds; } }

    protected virtual void Awake()
    {
        m_stateMachine = new StateMachine();
        _spawnState = new MonsterState_Spawning(this, m_stateMachine);
        _movingState = new MonsterState_Moving(this, m_stateMachine);
        _hurtState = new MonsterState_Hurt(this, m_stateMachine);
        _deadState = new MonsterState_Dead(this, m_stateMachine);
        _idleState = new MonsterState_Idle(this, m_stateMachine);
    }

    protected virtual void Start()
    {
        m_stateList.Add(MonsterStates.SPAWNING, _spawnState);
        m_stateList.Add(MonsterStates.MOVING, _movingState);
        m_stateList.Add(MonsterStates.HURT, _hurtState);
        m_stateList.Add(MonsterStates.DEAD, _deadState);
        m_stateList.Add(MonsterStates.IDLE, _idleState);
        m_stateMachine.Init(_spawnState);

        _collider = GetComponent<Collider2D>();
        _animator = GetComponent<Animator>();

        m_currentHP = _maxHP;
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
        {
            m_stateMachine.ChangeState(_deadState);
            AudioManager.Instance.PlayAudioClip(_deadSounds, 1);
        }
        else
        {
            m_stateMachine.ChangeState(_hurtState);
            AudioManager.Instance.PlayAudioClip(_hurtSounds, 1);
        }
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
        m_currentSpeed = _moveSpeed * percent;
    }

    public Vector3 GeneratePointNearPosition(Vector3 position, float range)
    {
        Vector3 screen_pos = Camera.main.WorldToScreenPoint(position);
        Debug.Log(screen_pos.ToString());
        Vector3 output = position + (new Vector3(Random.value, Random.value, 0) * range);
        Mathf.Clamp(output.x, Camera.main.scaledPixelHeight, 0);
        return output;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            collision.gameObject.GetComponent<iDamage>().TakeDamage(m_damage);
    }

    public void AnimationTriggerEvent(AnimationTriggers trigger)
    {
        MonsterState current = (MonsterState)m_stateMachine.CurrentState;
        current.AnimationTriggerEvent(trigger);
    }
}
