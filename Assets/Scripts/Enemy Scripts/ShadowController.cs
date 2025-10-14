using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class ShadowController : MonoBehaviour
{
    public enum AnimationTriggers { };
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
    Collider2D _collider;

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
        _stateMachine.ChangeState(_exposedState);
    }

    public void Die()
    {
        if(Random.value <= GameManager.Instance.GetDifficultyValue())
            Instantiate(_monsterList[Random.Range(0, _monsterList.Count - 1)], transform.position, Quaternion.identity);

        Destroy(gameObject);
    }

    public void ToggleCollider(bool setting)
    {
        _collider.enabled = setting;
    }
}
