using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public enum AnimationTriggers { };
    public enum PlayerStates {IDLE, AIM, FLASH, HURT, DEAD };

    //State machine variables
    Dictionary<PlayerStates, PlayerState> _stateList = new Dictionary<PlayerStates, PlayerState>();
    StateMachine _stateMachine;
    #region States
    PlayerState_Idle _idleState;
    PlayerState_Aim _aimState;
    #endregion

    //Outside components
    [SerializeField] InputActionAsset _playerActions;
    Camera _camera;
    PlayerInput _inputScript;
    public PlayerInput InputScript { get { return _inputScript; } }

    //Player variables
    [SerializeField] float _moveSpeed;
    float _currentSpeed;



    private void Awake()
    {
        _stateMachine = new StateMachine();
        _idleState = new PlayerState_Idle(this, _stateMachine);
        _aimState = new PlayerState_Aim(this, _stateMachine);

        _inputScript = new PlayerInput(_playerActions);
    }


    void Start()
    {
        _stateList.Add(PlayerStates.IDLE, _idleState);
        _stateList.Add(PlayerStates.AIM, _aimState);

        _inputScript.EnableInput();
        _stateMachine.Init(_idleState);
        _camera = FindFirstObjectByType<Camera>();

        _currentSpeed = _moveSpeed;
    }


    void Update()
    {
        _stateMachine.CurrentState.Update();
        Walk();
    }


    void Walk()
    {
        Vector2 input_vector = _inputScript.GetMoveVector() * _currentSpeed * Time.deltaTime;
        transform.position = new Vector2(transform.position.x + input_vector.x, transform.position.y + input_vector.y);
    }

    public Vector2 GetMouseDirection()
    {
        return (_camera.ScreenToWorldPoint(_inputScript.GetAimVector()) - transform.position).normalized;
    }

    public void SetWalkSpeed(float new_speed)
    {
        _currentSpeed = _moveSpeed * new_speed;
    }

    public PlayerState GetPlayerState(PlayerController.PlayerStates state)
    {
        return _stateList[state];
    }
}
