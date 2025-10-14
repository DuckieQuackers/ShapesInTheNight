using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour, iDamage
{
    public enum AnimationTriggers { };
    public enum PlayerStates {IDLE, AIM, FLASH, HURT, DEAD };

    //State machine variables
    Dictionary<PlayerStates, PlayerState> _stateList = new Dictionary<PlayerStates, PlayerState>();
    StateMachine _stateMachine;
    #region States
    PlayerState_Idle _idleState;
    PlayerState_Aim _aimState;
    PlayerState_Flash _flashState;
    #endregion

    //Outside components
    [SerializeField] InputActionAsset _playerActions;
    [SerializeField] GameObject _dartAsset;
    [SerializeField] GameObject _flashConeAsset;
    Camera _camera;
    PlayerInput _inputScript;
    public PlayerInput InputScript { get { return _inputScript; } }

    //Player variables
    [SerializeField] float _moveSpeed;
    [SerializeField] float _dartSpeed;
    [SerializeField] float _dartDamage;
    [SerializeField] float _maxHP;
    float _currentSpeed;
    float _currentHP;



    private void Awake()
    {
        _stateMachine = new StateMachine();
        _idleState = new PlayerState_Idle(this, _stateMachine);
        _aimState = new PlayerState_Aim(this, _stateMachine);
        _flashState = new PlayerState_Flash(this, _stateMachine);

        _inputScript = new PlayerInput(_playerActions);
    }


    void Start()
    {
        _stateList.Add(PlayerStates.IDLE, _idleState);
        _stateList.Add(PlayerStates.AIM, _aimState);
        _stateList.Add(PlayerStates.FLASH, _flashState);
        _stateMachine.Init(_idleState);
        UiManager.Instance.InitUI();

        _inputScript.EnableInput();

        _camera = FindFirstObjectByType<Camera>();

        _currentSpeed = _moveSpeed;
        _currentHP = _maxHP;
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

    public Vector3 GetMousePosition()
    {
        Vector3 mouse_vec = _camera.ScreenToWorldPoint(_inputScript.GetAimVector());
        mouse_vec.z = 0;

        return (mouse_vec - transform.position).normalized;
    }

    public void SetWalkSpeed(float new_speed)
    {
        _currentSpeed = _moveSpeed * new_speed;
    }

    public PlayerState GetPlayerState(PlayerStates state)
    {
        return _stateList[state];
    }

    public void Spawndart()
    {
        ProjectileScript dart = Instantiate(_dartAsset, transform.position, Quaternion.identity).GetComponent<ProjectileScript>();

        dart.Init(_dartDamage, GetMousePosition() * _dartSpeed);
    }

    public void SetConeActive(bool active)
    {
        _flashConeAsset.SetActive(active);
    }

    public void SetConeAngle()
    {
        _flashConeAsset.transform.rotation = Quaternion.LookRotation(transform.forward, -GetMousePosition());
    }

    public void TakeDamage(float damage)
    {
        _currentHP -= damage;
        UiManager.Instance.UpdateHealthBar(_currentHP/_maxHP);

        if(_currentHP <= 0) 
            GameManager.Instance.GameOver();
    }

    public void OnPause()
    {
        GameManager.Instance.TogglePause();
    }
}
