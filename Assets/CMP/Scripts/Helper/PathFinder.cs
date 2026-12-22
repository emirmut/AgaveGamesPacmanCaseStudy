using System.Collections.Generic;
using UnityEngine;

namespace CMP.Scripts.Helper
{
    public static class PathFinder
    {
        // Breadth-first search from the target back to the start, so the first link that reaches
        // the start is the first step of a shortest path.
        public static Direction GetDirectionTowards(GridData gridData, Vector2Int start, Vector2Int target,
            List<CellType> availableCells)
        {
            if (start == target)
            {
                return Direction.None;
            }

            var visited = new HashSet<Vector2Int> { target };
            var queue = new Queue<Vector2Int>();
            queue.Enqueue(target);

            while (queue.Count > 0)
            {
                var cell = queue.Dequeue();
                foreach (var direction in GameSettings.DirectionsToCheck)
                {
                    var neighbour = cell + direction.ToVector2Int();
                    if (neighbour == start)
                    {
                        return direction.Reverse();
                    }

                    if (gridData.IsCellMovable(neighbour, availableCells) && visited.Add(neighbour))
                    {
                        queue.Enqueue(neighbour);
                    }
                }
            }

            return Direction.None;
        }
    }
}
