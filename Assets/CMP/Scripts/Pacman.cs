using UnityEngine;

namespace CMP.Scripts
{
    public class Pacman : MonoBehaviour
    {
        public Animator Animator;
        private const string FailAnimationName = "FailAnimation";

        private GridData _gridData;
        private InputManager _inputManager;
        private Vector2Int _targetCell;
        private Direction _currentDirection;
        private Direction _requestedDirection;

        public void Initialize(GridData gridData, InputManager inputManager)
        {
            _gridData = gridData;
            _inputManager = inputManager;
            _targetCell = gridData.GetCoordsOfCellType(CellType.Pacman)[0];
            transform.position = (Vector2)_targetCell;
        }

        private void Update()
        {
            ReadInput();
            Move(Time.deltaTime / GameSettings.PacmanMovementDuration);
        }

        private void ReadInput()
        {
            var input = _inputManager.ConsumeInput();
            if (input == Direction.None)
            {
                return;
            }

            // Kept until the turn becomes possible, so the player can press before reaching a corner.
            _requestedDirection = input;

            // Turning back is the only turn allowed between two cells.
            if (!IsAtTargetCell() && _requestedDirection == _currentDirection.Reverse())
            {
                SetDirection(_requestedDirection);
            }
        }

        private void Move(float distance)
        {
            while (distance > 0f)
            {
                if (IsAtTargetCell() && !TryChooseDirection())
                {
                    return;
                }

                var position = (Vector2)transform.position;
                var nextPosition = Vector2.MoveTowards(position, _targetCell, distance);
                transform.position = nextPosition;
                distance -= Vector2.Distance(position, nextPosition);

                if (!IsAtTargetCell())
                {
                    return;
                }
            }
        }

        private bool TryChooseDirection()
        {
            if (CanMove(_requestedDirection))
            {
                SetDirection(_requestedDirection);
                return true;
            }

            if (CanMove(_currentDirection))
            {
                SetDirection(_currentDirection);
                return true;
            }

            return false;
        }

        private void SetDirection(Direction direction)
        {
            _currentDirection = direction;
            _targetCell += direction.ToVector2Int();
            transform.rotation = direction.ToQuaternion();
        }

        private bool CanMove(Direction direction)
        {
            var cell = _targetCell + direction.ToVector2Int();
            return direction != Direction.None && _gridData.GetCellAtOrDefault(cell, CellType.Invalid).GetIsMovable();
        }

        private bool IsAtTargetCell()
        {
            return (Vector2)transform.position == _targetCell;
        }
    }
}
