using UnityEngine;

public class fsm_npc : MonoBehaviour
{
    public enum NPCState {  Idle, Patrol, Chase, Search, Attack }
    public enum TargetStatus { None, Visible, Lost }

    [Header("States")]
    public NPCState currentState = NPCState.Patrol;
    public TargetStatus targetStatus = TargetStatus.None;

    [Header("Movements/Waypoints")]
    public Transform[] patrolPoints;
    public float patrolSpeed = 3.5f;
    public float chaseSpeed = 6f;

    [Header("Sensors/Timers")]
    public float viewRadius = 12f;
    public float viewAngle = 120f;
    public float attackRange = 1.8f;
    public float idleDuration = 2f;
    public float searchDuration = 3f;
    public LayerMask targetLayer;
    public LayerMask obstacleLayer;

}
