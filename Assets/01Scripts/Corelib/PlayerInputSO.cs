using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace _01Scripts.Corelib
{
    [CreateAssetMenu(fileName = "Player Input Data", menuName = "SO/Player Input", order = 0)]
    public class PlayerInputSO : ScriptableObject, InputActions.IPlayerActions
    {
        private InputActions _inputActions;

        public UnityEvent<Vector2> OnMoveKeyPressed;
        public UnityEvent<bool> OnJumpKeyPressed;
        
        private void OnEnable()
        {
            if (OnMoveKeyPressed == null)
                OnMoveKeyPressed = new UnityEvent<Vector2>();
            if (OnJumpKeyPressed == null)
                OnJumpKeyPressed = new UnityEvent<bool>();

            if (_inputActions == null)
            {
                _inputActions = new InputActions();
                _inputActions.Player.SetCallbacks(this);
            }
            _inputActions.Player.Enable();
        }

        private void OnDisable()
        {
            if (_inputActions != null)
                _inputActions.Player.Disable();
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            OnMoveKeyPressed?.Invoke(context.ReadValue<Vector2>());
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnJumpKeyPressed?.Invoke(true);
            }
            else if (context.canceled)
            {
                OnJumpKeyPressed?.Invoke(false);
            }
        }
    }
}

