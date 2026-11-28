using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System.Diagnostics;
using Debug = UnityEngine.Debug;

public class GridAStarAgent : MonoBehaviour
{
    public enum HeuristicType { Manhattan, Euclidean, Dijkstra }

    [Header("A* Settings")])]
    public HeuristicType heuristicType = HeuristicType.Manhattan;
    public Transform target;
    public LayerMask obstacleLayer;
    public int gridHeight = 20;
    public int gridWidth = 20;
    public float cellSizze = 1f;

    [Header("Movement/REPLAnning Settings")]
    public float moveSpeed = 5f;
    public float replanInterval = 0.5f;

    private List<Vector3> currentPath = new List<Vector3>();
    private int pathIndex = 0;
    private float replanTimer = 0f;

    class Node
    {
        public Vector2Int pos;
        public float
    }
}
