using System.Collections.Generic;
using UnityEngine;

namespace CMP.Scripts.AiStates
{
    public abstract class GhostState
    {
        // The cells open to a ghost that has left the house.
        protected static readonly List<CellType> MazeCells = new()
            { CellType.Empty, CellType.Pacman, CellType.JoinGameCell };

        protected readonly GhostBlackboard GhostBlackboard;

        protected GhostState(GhostBlackboard blackboard)
        {
            GhostBlackboard = blackboard;
        }

        protected abstract List<CellType> AvailableCells { get; }

        public virtual void Update()
        {
        }

        // Called each time the ghost reaches the centre of a cell.
        public abstract Direction ChooseDirection();

        protected bool CanMove(Direction direction)
        {
            var cell = GhostBlackboard.Ghost.CurrentCell + direction.ToVector2Int();
            return direction != Direction.None && GhostBlackboard.GridData.IsCellMovable(cell, AvailableCells);
        }

        protected void LookForPacman()
        {
            if (CanSeePacman())
            {
                GhostBlackboard.GameManager.ReportPacmanSeen();
            }
        }

        private bool CanSeePacman()
        {
            var ghost = GhostBlackboard.Ghost;
            var step = ghost.CurrentDirection.ToVector2Int();
            var pacmanCell = GhostBlackboard.Pacman.CurrentCell;
            var cell = Vector2Int.RoundToInt(ghost.transform.position);
            for (var i = 0; i < GameSettings.AiSightDistance; i++)
            {
                cell += step;
                if (!GhostBlackboard.GridData.IsCellMovable(cell, AvailableCells))
                {
                    return false;
                }

                if (cell == pacmanCell)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
