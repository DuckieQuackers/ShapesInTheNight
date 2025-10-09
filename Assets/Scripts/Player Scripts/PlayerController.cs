using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] InputActionAsset _playerActions;
    Camera _camera;
    PlayerInput _inputScript;

    [SerializeField] float _moveSpeed;
    float _currentSpeed;

    private void Awake()
    {
        _inputScript = new PlayerInput(_playerActions);
        _inputScript.EnableInput();
    }


    void Start()
    {
        _camera = FindFirstObjectByType<Camera>();
        _currentSpeed = _moveSpeed;
    }


    void Update()
    {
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
}
