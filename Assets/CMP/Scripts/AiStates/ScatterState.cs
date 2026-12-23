using System.Collections.Generic;
using UnityEngine;

namespace CMP.Scripts.AiStates
{
    public class ScatterState : GhostState
    {
        // Reused, so choosing a direction creates no garbage.
        private readonly List<Direction> _options = new();

        public ScatterState(GhostBlackboard blackboard) : base(blackboard)
        {
        }

        protected override List<CellType> AvailableCells => MazeCells;

        public override void Update()
        {
            LookForPacman();
            if (GhostBlackboard.GameManager.GameMode == GameMode.Chase)
            {
                GhostBlackboard.Ghost.ChangeState(new ChaseState(GhostBlackboard));
            }
        }

        public override Direction ChooseDirection()
        {
            var reverse = GhostBlackboard.Ghost.CurrentDirection.Reverse();
            _options.Clear();
            foreach (var direction in GameSettings.DirectionsToCheck)
            {
                if (direction != reverse && CanMove(direction))
                {
                    _options.Add(direction);
                }
            }

            return _options.Count > 0 ? _options[Random.Range(0, _options.Count)] : reverse;
        }
    }
}
