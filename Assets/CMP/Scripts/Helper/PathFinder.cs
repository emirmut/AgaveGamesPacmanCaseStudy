using System.Collections.Generic;
using UnityEngine;

namespace CMP.Scripts.Helper
{
    public static class PathFinder
    {
        // Reused between searches, so chasing creates no garbage.
        private static readonly HashSet<Vector2Int> Visited = new();
        private static readonly Queue<Vector2Int> CellsToCheck = new();

        // Breadth-first search from the target back to the start, so the first link that reaches
        // the start is the first step of a shortest path.
        public static Direction GetDirectionTowards(GridData gridData, Vector2Int start, Vector2Int target,
            List<CellType> availableCells)
        {
            if (start == target)
            {
                return Direction.None;
            }

            Visited.Clear();
            CellsToCheck.Clear();
            Visited.Add(target);
            CellsToCheck.Enqueue(target);

            while (CellsToCheck.Count > 0)
            {
                var cell = CellsToCheck.Dequeue();
                foreach (var direction in GameSettings.DirectionsToCheck)
                {
                    var neighbour = cell + direction.ToVector2Int();
                    if (neighbour == start)
                    {
                        return direction.Reverse();
                    }

                    if (gridData.IsCellMovable(neighbour, availableCells) && Visited.Add(neighbour))
                    {
                        CellsToCheck.Enqueue(neighbour);
                    }
                }
            }

            return Direction.None;
        }
    }
}
