using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public Vector2 MovementInput { get; private set; }
    public delegate void OnPlayerInputDelegate();
    public event OnPlayerInputDelegate OnShootEvent;
    public event OnPlayerInputDelegate OnRestartEvent;
    public void OnMove(InputValue value)
    {
        MovementInput = value.Get<Vector2>();
    }

    public void OnShoot(InputValue inputValue)
    {
        //if(inputValue.phase == InputActionPhase.Started)
        OnShootEvent?.Invoke();
    }

    public void OnRestart(InputValue inputValue)
    {
        //if(inputValue.phase == InputActionPhase.Started)
        OnRestartEvent?.Invoke();
    }
}
