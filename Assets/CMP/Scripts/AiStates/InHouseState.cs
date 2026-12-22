using System.Collections.Generic;
using UnityEngine;

namespace CMP.Scripts.AiStates
{
    public class InHouseState : GhostState
    {
        private float _remainingTime;

        public InHouseState(GhostBlackboard blackboard) : base(blackboard)
        {
        }

        protected override List<CellType> AvailableCells { get; } = new() { CellType.AiSpawnZone, CellType.Empty };

        public override void OnEnter()
        {
            _remainingTime = GhostBlackboard.JoinDelay;
        }

        public override void Update()
        {
            _remainingTime -= Time.deltaTime;
            if (_remainingTime <= 0f)
            {
                GhostBlackboard.Ghost.ChangeState(new JoiningGameState(GhostBlackboard));
            }
        }

        public override Direction ChooseDirection()
        {
            return CanMove(Direction.Up) ? Direction.Up : Direction.Down;
        }
    }
}
