using System.Collections.Generic;
using UnityEngine;

namespace CMP.Scripts.AiStates
{
    public class ScatterState : GhostState
    {
        public ScatterState(GhostBlackboard blackboard) : base(blackboard)
        {
        }

        protected override List<CellType> AvailableCells { get; } = new()
            { CellType.Empty, CellType.Pacman, CellType.JoinGameCell };

        public override void Update()
        {
            if (CanSeePacman())
            {
                GhostBlackboard.GameManager.StartChase();
            }

            if (GhostBlackboard.GameManager.GameMode == GameMode.Chase)
            {
                GhostBlackboard.Ghost.ChangeState(new ChaseState(GhostBlackboard));
            }
        }

        public override Direction ChooseDirection()
        {
            var reverse = GhostBlackboard.Ghost.CurrentDirection.Reverse();
            var options = new List<Direction>();
            foreach (var direction in GameSettings.DirectionsToCheck)
            {
                if (direction != reverse && CanMove(direction))
                {
                    options.Add(direction);
                }
            }

            return options.Count > 0 ? options[Random.Range(0, options.Count)] : reverse;
        }

        private bool CanSeePacman()
        {
            var ghost = GhostBlackboard.Ghost;
            var cell = Vector2Int.RoundToInt(ghost.transform.position);
            for (var i = 0; i < GameSettings.AiSightDistance; i++)
            {
                cell += ghost.CurrentDirection.ToVector2Int();
                if (!GhostBlackboard.GridData.IsCellMovable(cell, AvailableCells))
                {
                    return false;
                }

                if (cell == GhostBlackboard.Pacman.CurrentCell)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
