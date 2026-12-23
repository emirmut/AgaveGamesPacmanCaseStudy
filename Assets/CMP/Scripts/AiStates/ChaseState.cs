using System.Collections.Generic;
using CMP.Scripts.Helper;

namespace CMP.Scripts.AiStates
{
    public class ChaseState : GhostState
    {
        public ChaseState(GhostBlackboard blackboard) : base(blackboard)
        {
        }

        protected override List<CellType> AvailableCells => MazeCells;

        public override void Update()
        {
            LookForPacman();
            if (GhostBlackboard.GameManager.GameMode == GameMode.Scatter)
            {
                GhostBlackboard.Ghost.ChangeState(new ScatterState(GhostBlackboard));
            }
        }

        public override Direction ChooseDirection()
        {
            var ghost = GhostBlackboard.Ghost;
            if (!IsAtCorner(ghost.CurrentDirection))
            {
                return ghost.CurrentDirection;
            }

            return PathFinder.GetDirectionTowards(GhostBlackboard.GridData, ghost.CurrentCell,
                GhostBlackboard.Pacman.CurrentCell, AvailableCells);
        }

        // A corner is a cell where the ghost can turn, or has to.
        private bool IsAtCorner(Direction currentDirection)
        {
            foreach (var direction in GameSettings.DirectionsToCheck)
            {
                var isTurn = direction != currentDirection && direction != currentDirection.Reverse();
                if (isTurn && CanMove(direction))
                {
                    return true;
                }
            }

            return !CanMove(currentDirection);
        }
    }
}
