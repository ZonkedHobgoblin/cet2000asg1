using UnityEngine;

public class GridAStarAgent : MonoBehaviour
{
    public enum HeuristicType { Manhattan, Euclidean, Dijkstra }

    [Header("A* Settings")])]
    public HeuristicType heuristicType = HeuristicType.Manhattan;
    public Transform target;
    public LayerMask obstacleLayer;
    public int gridHeight = 20;
    public int gridWidth = 20;
}
