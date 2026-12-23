using DG.Tweening;
using UnityEngine;

namespace CMP.Scripts
{
    public class Pacman : MonoBehaviour
    {
        public Animator Animator;
        public SpriteRenderer SpriteRenderer;
        public ParticleSystem VanishParticles;

        private GridData _gridData;
        private InputManager _inputManager;
        private Vector2Int _targetCell;
        private Direction _currentDirection;
        private Direction _requestedDirection;

        public Vector2Int CurrentCell => Vector2Int.RoundToInt(transform.position);

        public void Initialize(GridData gridData, InputManager inputManager)
        {
            _gridData = gridData;
            _inputManager = inputManager;
            _targetCell = gridData.GetCoordsOfCellType(CellType.Pacman)[0];
            transform.position = (Vector2)_targetCell;
        }

        public void Fail()
        {
            // Pacman fades out while the particles rise from his shape.
            Animator.enabled = false;
            SpriteRenderer.DOFade(0f, GameSettings.VanishDuration).SetLink(gameObject);
            VanishParticles.Play();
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
            if (!transform.IsAtCell(_targetCell) && _requestedDirection == _currentDirection.Reverse())
            {
                SetDirection(_requestedDirection);
            }
        }

        private void Move(float distance)
        {
            while (distance > 0f)
            {
                if (transform.IsAtCell(_targetCell) && !TryChooseDirection())
                {
                    return;
                }

                distance = transform.MoveTowardsCell(_targetCell, distance);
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
    }
}
