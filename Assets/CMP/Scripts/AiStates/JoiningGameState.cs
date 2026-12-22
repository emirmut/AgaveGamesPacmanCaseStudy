using System.Collections.Generic;
using CMP.Scripts.Helper;
using UnityEngine;

namespace CMP.Scripts.AiStates
{
    public class JoiningGameState : GhostState
    {
        private readonly Vector2Int _joinCell;

        public JoiningGameState(GhostBlackboard blackboard) : base(blackboard)
        {
            _joinCell = blackboard.GridData.GetCoordsOfCellType(CellType.JoinGameCell)[0];
        }

        protected override List<CellType> AvailableCells { get; } = new()
            { CellType.AiSpawnZone, CellType.Empty, CellType.AiGate, CellType.JoinGameCell };

        public override void Update()
        {
            if (GhostBlackboard.Ghost.transform.IsAtCell(_joinCell))
            {
                GhostBlackboard.Ghost.ChangeState(new ScatterState(GhostBlackboard));
            }
        }

        public override Direction ChooseDirection()
        {
            return PathFinder.GetDirectionTowards(GhostBlackboard.GridData, GhostBlackboard.Ghost.CurrentCell,
                _joinCell, AvailableCells);
        }
    }
}
