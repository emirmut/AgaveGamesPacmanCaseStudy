using System.Collections.Generic;
using UnityEngine;

namespace CMP.Scripts
{
    public static class Extensions
    {
        public static bool GetIsMovable(this CellType cellType)
        {
            return cellType is CellType.Pacman or CellType.Empty or CellType.JoinGameCell;
        }

        public static List<Vector2Int> GetNeighbours(this Vector2Int cellCoords)
        {
            return new List<Vector2Int>
            {
                cellCoords + Vector2Int.left, 
                cellCoords + Vector2Int.right, 
                cellCoords + Vector2Int.up,
                cellCoords + Vector2Int.down
            };
        }

        public static Vector2Int ToVector2Int(this Direction direction)
        {
            return direction switch
            {
                Direction.Left => Vector2Int.left,
                Direction.Right => Vector2Int.right,
                Direction.Up => Vector2Int.up,
                Direction.Down => Vector2Int.down,
                _ => Vector2Int.zero
            };
        }

        public static Direction Reverse(this Direction direction)
        {
            return direction switch
            {
                Direction.Left => Direction.Right,
                Direction.Right => Direction.Left,
                Direction.Up => Direction.Down,
                Direction.Down => Direction.Up,
                _ => Direction.None
            };
        }

        public static bool IsAtCell(this Transform transform, Vector2Int cell)
        {
            return (Vector2)transform.position == cell;
        }

        // Returns the distance left over after reaching the cell, or 0 if it was not reached.
        public static float MoveTowardsCell(this Transform transform, Vector2Int cell, float distance)
        {
            var position = (Vector2)transform.position;
            transform.position = Vector2.MoveTowards(position, cell, distance);
            return transform.IsAtCell(cell) ? distance - Vector2.Distance(position, cell) : 0f;
        }

        // The sprites face up when they are not rotated.
        public static Quaternion ToQuaternion(this Direction direction)
        {
            return direction switch
            {
                Direction.Left => Quaternion.Euler(0f, 0f, 90f),
                Direction.Right => Quaternion.Euler(0f, 0f, -90f),
                Direction.Down => Quaternion.Euler(0f, 0f, 180f),
                _ => Quaternion.identity
            };
        }
    }
}
