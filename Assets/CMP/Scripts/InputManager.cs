using UnityEngine;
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

        // Returns the last press once, so only one object should read it.
        public Direction ConsumeInput()
        {
            var direction = _requestedDirection;
            _requestedDirection = Direction.None;
            return direction;
        }
    }
}