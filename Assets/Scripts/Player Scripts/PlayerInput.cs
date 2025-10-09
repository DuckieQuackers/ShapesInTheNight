using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput
{
    InputActionAsset _playerInput;
    InputAction _moveAction;
    InputAction _aimAction;
    InputAction _flashAction;
    InputAction _shootAction;

    public PlayerInput(InputActionAsset player_input_asset) 
    {
        _playerInput = player_input_asset;
        _moveAction = _playerInput.FindAction("Move");
        _aimAction = _playerInput.FindAction("Aim");
        _flashAction = _playerInput.FindAction("Flash");
        _shootAction = _playerInput.FindAction("Shoot");
    }

    public void EnableInput()
    {
        _playerInput.FindActionMap("Gameplay").Enable();
    }

    public void DisableInput()
    {
        _playerInput.FindActionMap("Gameplay").Disable();
    }

    public Vector2 GetMoveVector()
    {
        return _moveAction.ReadValue<Vector2>();
    }

    public Vector2 GetAimVector()
    {
        return _aimAction.ReadValue<Vector2>();
    }

    public float GetShootInput()
    {
        return _shootAction.ReadValue<float>();
    }
    public float GetFlashInput()
    {
        return _flashAction.ReadValue<float>();
    }
}
