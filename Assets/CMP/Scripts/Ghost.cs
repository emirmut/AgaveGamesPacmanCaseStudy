using CMP.Scripts.AiStates;
using UnityEngine;

namespace CMP.Scripts
{
    public class Ghost : MonoBehaviour
    {
        public GameObject LeftEye;
        public GameObject RightEye;

        private GhostState _state;

        // The cell the ghost is on, or moving to when it is between two cells.
        public Vector2Int CurrentCell { get; private set; }
        public Direction CurrentDirection { get; private set; }

        public void Initialize(GhostBlackboard blackboard, Vector2Int spawnCell)
        {
            CurrentCell = spawnCell;
            transform.position = (Vector2)spawnCell;
            ChangeState(new InHouseState(blackboard));
        }

        public void ChangeState(GhostState state)
        {
            _state = state;
        }

        private void Update()
        {
            _state.Update();
            Move(Time.deltaTime / DifficultySetting.AiMovementDuration);
        }

        private void Move(float distance)
        {
            while (distance > 0f)
            {
                if (transform.IsAtCell(CurrentCell))
                {
                    SetDirection(_state.ChooseDirection());
                    if (CurrentDirection == Direction.None)
                    {
                        return;
                    }
                }

                distance = transform.MoveTowardsCell(CurrentCell, distance);
            }
        }

        private void SetDirection(Direction direction)
        {
            CurrentDirection = direction;
            CurrentCell += direction.ToVector2Int();

            var eyeRotation = direction.ToQuaternion();
            LeftEye.transform.rotation = eyeRotation;
            RightEye.transform.rotation = eyeRotation;
        }
    }
}
