// asg1 task 3 cet2000
// to do comments
using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System.Diagnostics;

public class GridAStarAgent : MonoBehaviour
{
    public enum HeuristicType { Manhattan, Euclidean, Dijkstra }
    public HeuristicType heuristic = HeuristicType.Manhattan;
    public Transform target;
    public LayerMask obstacleLayer;
    public int gridHeight = 20;
    public int gridWidth = 20;
    public float cellSize = 1f;
    public float moveSpeed = 5f;
    public float replanInterval = 0.5f;

    private List<Vector3> currentPath = new List<Vector3>();
    private int pathIndex = 0;
    private float replanTimer = 0f;

    // definition of nodes
    class Node
    {
        public Vector2Int pos;
        public float gCost, hCost;
        public float FCost => gCost + hCost;
        public Node parent;

        public Node(Vector2Int pos) => this.pos = pos;
    }



    // helper functions/methods for working with grid based vectors and world based vectors, alongside some checks
    Vector2Int WorldToGrid(Vector3 worldPos) => new Vector2Int(Mathf.RoundToInt(worldPos.x / cellSize), Mathf.RoundToInt(worldPos.z / cellSize));
    Vector3 GridToWorld(Vector2Int gridPos) => new Vector3(gridPos.x * cellSize, transform.position.y, gridPos.y * cellSize);
    bool InBounds(Vector2Int p) => p.x >= 0 && p.x < gridWidth && p.y >= 0 && p.y < gridHeight;
    bool IsWalkable(Vector2Int p) => InBounds(p) && !Physics.CheckSphere(GridToWorld(p), cellSize * 0.4f, obstacleLayer);

    // switch between hueristics to easily compare
    float GetHeuristic(Vector2Int a, Vector2Int b)
    {
        return heuristic switch
        {
            HeuristicType.Dijkstra => 0f,
            HeuristicType.Manhattan => Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y),
            HeuristicType.Euclidean => Vector2Int.Distance(a, b)
        };
    }

    // method for pathfinding, taking positions of start & goal
    List<Vector3> FindPath(Vector2Int startPos, Vector2Int goalPos)
    {
        Stopwatch sw = Stopwatch.StartNew();
        int nodesExpanded = 0;

        List<Node> openList = new List<Node>();
        HashSet<Vector2Int> closedSet = new HashSet<Vector2Int>();
        Dictionary<Vector2Int, Node> allNodes = new Dictionary<Vector2Int, Node>();
        

        Node startNode = new Node(startPos) {  gCost = 0, hCost = GetHeuristic(startPos, goalPos) };
        openList.Add(startNode);
        allNodes[startPos] = startNode;

        Vector2Int[] dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        while (openList.Count > 0)
        {
            Node current = openList[0];
            // pick node with lowest fcost, tie break with hcost
            for (int i = 1; i < openList.Count; i++)
            {
                if (openList[i].FCost < current.FCost || (openList[i].FCost == current.FCost && openList[i].hCost < current.hCost))
                {
                    current = openList[i];

                }
            }

            //
            openList.Remove(current);
            closedSet.Add(current.pos);
            nodesExpanded++;

            if (current.pos == goalPos)
            {
                // compare most recent node with goal pos, stop timers, gets path's length via retrace and outputs stats
                sw.Stop();
                List<Vector3> path = RetracePath(current); // to do retrace
                UnityEngine.Debug.Log($"{heuristic}, path legnth: {path.Count}, nodes expaneded: {nodesExpanded}, time taken: {sw.Elapsed.TotalMilliseconds:F3}ms");
                return path;
            }

            // check 4 neighbours and update costs if shorter path found
            foreach (Vector2Int d in dirs)
            {
                Vector2Int neighbourPos = current.pos + d;
                if (closedSet.Contains(neighbourPos) || !IsWalkable(neighbourPos))
                {
                    continue;
                }

                float tentativeG = current.gCost + 1f;
                if (!allNodes.TryGetValue(neighbourPos, out Node neighbour))
                {
                    neighbour = new Node(neighbourPos) { gCost = Mathf.Infinity };
                    allNodes[neighbourPos] = neighbour;
                }

                if (tentativeG < neighbour.gCost)
                {

                    neighbour.parent = current;
                    neighbour.gCost = tentativeG;
                    neighbour.hCost = GetHeuristic(neighbourPos, goalPos);
                    if (!openList.Contains(neighbour))
                    {
                        openList.Add(neighbour);
                    }
                }
            }
        }

        // if no path has been found, stopwatch stopped and outputs stats
        sw.Stop();
        UnityEngine.Debug.Log($"{heuristic} found no path, nodes expaneded: {nodesExpanded}, time taken: {sw.Elapsed.TotalMilliseconds:F3}ms");
        return new List<Vector3>();
        }

        //walk backwards from goal to start via parents and then reverses
        List<Vector3> RetracePath(Node endNode)
        {
            List<Vector3> path = new List<Vector3>();
            Node current = endNode;
            
            while (current != null)
            {
                path.Add(GridToWorld(current.pos));
                current = current.parent;
            }

            path.Reverse();
            return path;
        }

    void Update()
    {
        // on update, increments the timer between replans, checks it hasnt exceeded the interval (if it has, runs FindPath again)
        if (target == null) return;

        replanTimer += Time.deltaTime;
        if (replanTimer > replanInterval)
        {
            replanTimer = 0f;
            currentPath = FindPath(WorldToGrid(transform.position), WorldToGrid(target.position));
            pathIndex = 0;
        }

        if (currentPath != null && pathIndex < currentPath.Count)
        {
            Vector3 nextPoint = currentPath[pathIndex];
            Vector3 dir = nextPoint - transform.position;
            dir.y = 0;

            if (dir.magnitude < 0.2f)
            {
                pathIndex++;
            }

            else
            {
                transform.forward = dir.normalized;
                transform.position += dir.normalized * moveSpeed * Time.deltaTime;
            }
        }

    }

    // draws a line along the found path
    void OnDrawGizmos()
        
    {
        if (currentPath == null || currentPath.Count < 2) return;

        Gizmos.color = Color.cyan;
        for (int i = 0; i < currentPath.Count - 1; i++)
        {
            Gizmos.DrawLine(currentPath[i], currentPath[i + 1]);
        }
    }
}
