using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CMP.Scripts
{
    public enum Direction
    {
        None,
        Left,
        Right,
        Up,
        Down
    }
    
    public class InputManager : MonoBehaviour
    {
        public Button LeftButton;
        public Button RightButton;
        public Button UpButton;
        public Button DownButton;

        private Direction _requestedDirection;

        private void Awake()
        {
            LeftButton.onClick.AddListener(() => _requestedDirection = Direction.Left);
            RightButton.onClick.AddListener(() => _requestedDirection = Direction.Right);
            UpButton.onClick.AddListener(() => _requestedDirection = Direction.Up);
            DownButton.onClick.AddListener(() => _requestedDirection = Direction.Down);
        }

        // Read directly to keep it simple: the keys are only a shortcut for testing on a PC.
        // Input Actions would be the better choice if the controls had to be rebindable or support gamepads.
        private void Update()
        {
            // Keys still work behind the settings screen, which pauses the game, so they are ignored there.
            var keyboard = Keyboard.current;
            if (keyboard == null || Time.timeScale == 0f)
            {
                return;
            }

            if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
            {
                _requestedDirection = Direction.Left;
            }
            else if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)
            {
                _requestedDirection = Direction.Right;
            }
            else if (keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame)
            {
                _requestedDirection = Direction.Up;
            }
            else if (keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame)
            {
                _requestedDirection = Direction.Down;
            }
        }

        // Returns the last press once, so only one object should read it.
        public Direction ConsumeInput()
        {
            var direction = _requestedDirection;
            _requestedDirection = Direction.None;
            return direction;
        }
    }
}