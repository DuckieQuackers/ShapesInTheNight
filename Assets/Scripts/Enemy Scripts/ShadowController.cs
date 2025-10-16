using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class ShadowController : MonoBehaviour
{
    public enum AnimationTriggers {FINISHED_SPAWNING, FINISHED_EXPOSED };
    public enum ShadowStates {SPAWNING, ROAMING, EXPOSED};

    //State machine variables
    Dictionary<ShadowStates, ShadowState> _stateList = new Dictionary<ShadowStates, ShadowState>();
    StateMachine _stateMachine;
    #region Shadow States
    ShadowState_Spawning _spawningState;
    ShadowState_Roaming _roamingState;
    ShadowState_Exposed _exposedState;
    #endregion

    [SerializeField] List<GameObject> _monsterList;
    [SerializeField] List<AudioClip> _exposedSounds;
    Collider2D _collider;
    Animator _animator;

    [SerializeField] float _moveSpeed;
    [SerializeField] float _damage;
    [SerializeField] float _pointValue;

    public float MoveSpeed { get { return _moveSpeed; } }
    public float PointValue { get { return _pointValue; } }

    private void Awake()
    {
        _stateMachine = new StateMachine();

        _spawningState = new ShadowState_Spawning(this, _stateMachine);
        _roamingState = new ShadowState_Roaming(this, _stateMachine);
        _exposedState = new ShadowState_Exposed(this, _stateMachine);
    }

    void Start()
    {
        _stateList.Add(ShadowStates.SPAWNING, _spawningState);
        _stateList.Add(ShadowStates.ROAMING, _roamingState);
        _stateList.Add(ShadowStates.EXPOSED, _exposedState);
        _stateMachine.Init(_spawningState);

        _collider = GetComponent<Collider2D>();
        _animator = GetComponent<Animator>();
        ToggleCollider(false);
    }


    void Update()
    {
        _stateMachine.CurrentState.Update();
    }

    public ShadowState GetShadowState(ShadowStates state)
    {
        return _stateList[state];
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            collision.gameObject.GetComponent<iDamage>().TakeDamage(_damage);
    }

    public void Expose()
    {
        if (_stateMachine.CurrentState != _spawningState)
        {
            AudioManager.Instance.PlayAudioClip(_exposedSounds, 1);
            _animator.SetTrigger("Exposed");
            _stateMachine.ChangeState(_exposedState);
        }
    }

    public void Die()
    {
        if(Random.value <= GameManager.Instance.GetDifficultyValue())
            Instantiate(_monsterList[Random.Range(0, _monsterList.Count)], transform.position, Quaternion.identity);

        Destroy(gameObject);
    }

    public void ToggleCollider(bool setting)
    {
        _collider.enabled = setting;
    }

    public void AnimationTriggerEvent(AnimationTriggers trigger)
    {
        ShadowState current = (ShadowState) _stateMachine.CurrentState;
        current.AnimationTriggerEvent(trigger);
    }
}
