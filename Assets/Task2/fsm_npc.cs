using UnityEngine;
using UnityEditor;

public class fsm_npc : MonoBehaviour
{
    public enum NPCState { Idle, Patrol, Chase, Search, Attack }
    public enum TargetStatus { None, Visible, InAttackRange }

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


    private int currentWaypoint = 0;
    private float stateTimer = 0f;
    private Transform currentTarget;
    private Vector3 lastKnownPos;

    void Update()
    {
        UpdateTargetStatus();

        switch (currentState)
        {
            case NPCState.Idle: HandleIdle(); break;
            case NPCState.Patrol: HandlePatrol(); break;
            case NPCState.Chase: HandleChase(); break;
            case NPCState.Search: HandleSearch(); break;
            case NPCState.Attack: HandleAttack(); break;
        }

    }

    // used to reset tiemrs
    void SwitchState(NPCState nextState)
    {
        currentState = nextState;
        stateTimer = 0f;
    }

 
    void UpdateTargetStatus()
    {
        // updates the current target based on if its occluded and in the FOV/range
        currentTarget = null;
        targetStatus = TargetStatus.None;
        float closestDist = Mathf.Infinity;

        Collider[] hits = Physics.OverlapSphere(transform.position, viewRadius, targetLayer);
        foreach (Collider c in hits)
        {
            Vector3 toTarget = c.transform.position - transform.position;
            toTarget.y = 0;
            float dist = toTarget.magnitude;

            if (Vector3.Angle(transform.forward, toTarget.normalized) < viewAngle * 0.5f)
            {
                if (!Physics.Raycast(transform.position, toTarget.normalized, dist, obstacleLayer))
                {
                    if (dist < closestDist)
                    {
                        closestDist = dist;
                        currentTarget = c.transform;
                    }
                }
            }
        }

        if (currentTarget != null)
        {
            lastKnownPos = currentTarget.position;
            targetStatus = (closestDist <= attackRange) ? TargetStatus.InAttackRange : TargetStatus.Visible;
        }
    }

    // helper to move npc
    void MoveTowards(Vector3 targetPos, float speed)
    {
        Vector3 dir = targetPos - transform.position;
        dir.y = 0;
        if (dir.sqrMagnitude > 0.01f)
        {
            transform.forward = dir.normalized;
            transform.position += dir.normalized * speed * Time.deltaTime;
        }
    }

    
    // handles each state's behavior VVVVVVVVVVVVVVVV

    void HandleIdle()
    {
        if (targetStatus != TargetStatus.None)
        {
            SwitchState(NPCState.Chase);
            return;
        }

        stateTimer += Time.deltaTime;
        if (stateTimer > idleDuration)
        {
            SwitchState(NPCState.Patrol);
        }
    }

    void HandlePatrol()
    {
        if (targetStatus != TargetStatus.None)
        {
            SwitchState(NPCState.Chase);
            return;
        }

        if (patrolPoints.Length == 0) return;

        Vector3 waypointPos = patrolPoints[currentWaypoint].position;
        waypointPos.y = transform.position.y;
        MoveTowards(waypointPos, patrolSpeed);

        if (Vector3.Distance(transform.position, waypointPos) < 0.5f)
        {
            currentWaypoint = (currentWaypoint + 1) % patrolPoints.Length;
            SwitchState(NPCState.Idle);
        }
    }

    void HandleSearch()
    {
        if (targetStatus != TargetStatus.None)
        {
            SwitchState(NPCState.Chase);
            return;
        }

        MoveTowards(lastKnownPos, patrolSpeed);
        stateTimer += Time.deltaTime;

        if (stateTimer >= searchDuration)
        {
            SwitchState(NPCState.Patrol);
        }
    }

    void HandleAttack()
    {
        if (currentTarget != null)
        {
            Destroy(currentTarget.gameObject);
        }
        
        SwitchState(NPCState.Patrol);
    }

    void HandleChase()
    {
        if (targetStatus == TargetStatus.InAttackRange)
        {
            SwitchState(NPCState.Attack);
            return;
        }

        if (targetStatus == TargetStatus.None)
        {
            SwitchState(NPCState.Search);
            return;
        }

        MoveTowards(currentTarget.position, chaseSpeed);
    }

    private void OnDrawGizmos()
    {
        // draw FOV & attack range, line to waypoint and display states as text
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewRadius);

        Vector3 leftDir = Quaternion.Euler(0, -viewAngle * 0.5f, 0) * transform.forward;
        Vector3 rightDir = Quaternion.Euler(0, viewAngle * 0.5f, 0) * transform.forward;
        Gizmos.DrawLine(transform.position, transform.position + leftDir * viewRadius);
        Gizmos.DrawLine(transform.position, transform.position + rightDir * viewRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        if (currentTarget != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, currentTarget.position);
        }

        if (currentState == NPCState.Patrol && patrolPoints.Length > 0)
        {
            Debug.DrawLine(transform.position, patrolPoints[currentWaypoint].position, Color.green);
        }

        #if UNITY_EDITOR
                UnityEditor.Handles.Label(
                    transform.position + Vector3.up * 2f,
                    $"State: {currentState}\nTarget: {targetStatus}"
                );
        #endif
    }

}
