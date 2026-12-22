using System.Collections.Generic;

namespace CMP.Scripts.AiStates
{
    public abstract class GhostState
    {
        protected GhostState(GhostBlackboard blackboard)
        {
            GhostBlackboard = blackboard;
        }

        protected GhostBlackboard GhostBlackboard;
        protected abstract List<CellType> AvailableCells { get; }

        public virtual void OnEnter()
        {
        }

        public abstract void Update();

        // Called each time the ghost reaches the centre of a cell.
        public abstract Direction ChooseDirection();

        protected bool CanMove(Direction direction)
        {
            var cell = GhostBlackboard.Ghost.CurrentCell + direction.ToVector2Int();
            return direction != Direction.None && GhostBlackboard.GridData.IsCellMovable(cell, AvailableCells);
        }
    }
}
