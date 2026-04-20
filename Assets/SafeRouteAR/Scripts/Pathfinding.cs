using System.Collections.Generic;
using UnityEngine;

namespace SafeRouteAR
{
    public class PathResult
    {
        public GridCell Person { get; set; }
        public GridCell Exit { get; set; }
        public List<GridCell> Cells { get; set; }
        public float Cost { get; set; }
        public string FailureReason { get; set; }
        public bool Success => Cells != null && Cells.Count > 0 && Exit != null;
    }

    public static class Pathfinding
    {
        private static readonly Vector2Int[] Directions =
        {
            new Vector2Int(1, 0),
            new Vector2Int(-1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, -1)
        };

        public static List<PathResult> CalculateRoutes(GridCell[,] cells)
        {
            List<PathResult> routes = new List<PathResult>();
            if (cells == null)
            {
                return routes;
            }

            List<GridCell> people = FindCells(cells, CellType.Person);
            List<GridCell> exits = FindCells(cells, CellType.Exit);

            if (people.Count == 0)
            {
                return routes;
            }

            foreach (GridCell person in people)
            {
                if (exits.Count == 0)
                {
                    routes.Add(new PathResult
                    {
                        Person = person,
                        FailureReason = "No exits placed."
                    });
                    continue;
                }

                PathResult bestRoute = null;
                foreach (GridCell exit in exits)
                {
                    PathResult candidate = FindPath(cells, person, exit);
                    if (candidate.Success && (bestRoute == null || candidate.Cost < bestRoute.Cost))
                    {
                        bestRoute = candidate;
                    }
                }

                routes.Add(bestRoute ?? new PathResult
                {
                    Person = person,
                    FailureReason = "No reachable exit."
                });
            }

            return routes;
        }

        private static PathResult FindPath(GridCell[,] cells, GridCell start, GridCell goal)
        {
            if (start == null || goal == null)
            {
                return new PathResult
                {
                    Person = start,
                    Exit = goal,
                    FailureReason = "Invalid path endpoints."
                };
            }

            int width = cells.GetLength(0);
            int height = cells.GetLength(1);
            float[,] gScore = new float[width, height];
            Vector2Int[,] cameFrom = new Vector2Int[width, height];
            bool[,] hasCameFrom = new bool[width, height];
            bool[,] closed = new bool[width, height];
            List<Vector2Int> open = new List<Vector2Int>();

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    gScore[x, y] = float.PositiveInfinity;
                }
            }

            Vector2Int startPosition = new Vector2Int(start.X, start.Y);
            Vector2Int goalPosition = new Vector2Int(goal.X, goal.Y);
            gScore[start.X, start.Y] = 0f;
            open.Add(startPosition);

            while (open.Count > 0)
            {
                Vector2Int current = PopLowestScore(open, gScore, goalPosition);
                if (current == goalPosition)
                {
                    List<GridCell> path = ReconstructPath(cells, cameFrom, hasCameFrom, current);
                    return new PathResult
                    {
                        Person = start,
                        Exit = goal,
                        Cells = path,
                        Cost = gScore[current.x, current.y]
                    };
                }

                closed[current.x, current.y] = true;

                foreach (Vector2Int direction in Directions)
                {
                    Vector2Int neighbor = current + direction;
                    if (!IsInside(cells, neighbor) || closed[neighbor.x, neighbor.y])
                    {
                        continue;
                    }

                    GridCell neighborCell = cells[neighbor.x, neighbor.y];
                    if (IsBlocked(neighborCell))
                    {
                        continue;
                    }

                    float tentativeScore = gScore[current.x, current.y] + GetMovementCost(cells, neighborCell);
                    if (tentativeScore >= gScore[neighbor.x, neighbor.y])
                    {
                        continue;
                    }

                    cameFrom[neighbor.x, neighbor.y] = current;
                    hasCameFrom[neighbor.x, neighbor.y] = true;
                    gScore[neighbor.x, neighbor.y] = tentativeScore;

                    if (!open.Contains(neighbor))
                    {
                        open.Add(neighbor);
                    }
                }
            }

            return new PathResult
            {
                Person = start,
                Exit = goal,
                FailureReason = "No reachable exit."
            };
        }

        private static Vector2Int PopLowestScore(List<Vector2Int> open, float[,] gScore, Vector2Int goal)
        {
            int bestIndex = 0;
            float bestScore = float.PositiveInfinity;
            for (int i = 0; i < open.Count; i++)
            {
                Vector2Int candidate = open[i];
                float score = gScore[candidate.x, candidate.y] + Manhattan(candidate, goal);
                if (score < bestScore)
                {
                    bestScore = score;
                    bestIndex = i;
                }
            }

            Vector2Int result = open[bestIndex];
            open.RemoveAt(bestIndex);
            return result;
        }

        private static List<GridCell> ReconstructPath(
            GridCell[,] cells,
            Vector2Int[,] cameFrom,
            bool[,] hasCameFrom,
            Vector2Int current)
        {
            List<GridCell> path = new List<GridCell> { cells[current.x, current.y] };
            while (hasCameFrom[current.x, current.y])
            {
                current = cameFrom[current.x, current.y];
                path.Add(cells[current.x, current.y]);
            }

            path.Reverse();
            return path;
        }

        private static List<GridCell> FindCells(GridCell[,] cells, CellType type)
        {
            List<GridCell> matches = new List<GridCell>();
            int width = cells.GetLength(0);
            int height = cells.GetLength(1);
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (cells[x, y] != null && cells[x, y].Type == type)
                    {
                        matches.Add(cells[x, y]);
                    }
                }
            }

            return matches;
        }

        private static bool IsBlocked(GridCell cell)
        {
            return cell == null || cell.Type == CellType.Wall || cell.Type == CellType.Fire;
        }

        private static float GetMovementCost(GridCell[,] cells, GridCell cell)
        {
            float cost = cell.Type == CellType.Smoke ? 5f : 1f;
            if (IsAdjacentToFire(cells, cell.X, cell.Y))
            {
                cost += 8f;
            }

            return cost;
        }

        private static bool IsAdjacentToFire(GridCell[,] cells, int x, int y)
        {
            foreach (Vector2Int direction in Directions)
            {
                Vector2Int neighbor = new Vector2Int(x, y) + direction;
                GridCell neighborCell = IsInside(cells, neighbor) ? cells[neighbor.x, neighbor.y] : null;
                if (neighborCell != null && neighborCell.Type == CellType.Fire)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsInside(GridCell[,] cells, Vector2Int position)
        {
            return position.x >= 0 &&
                   position.y >= 0 &&
                   position.x < cells.GetLength(0) &&
                   position.y < cells.GetLength(1);
        }

        private static int Manhattan(Vector2Int a, Vector2Int b)
        {
            return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
        }
    }
}
