using System;
using System.Collections.Generic;
using UnityEngine;
using static fsm_npc;

public enum Nodestate {  Running, Succeeded, Fail };



public class Btguard : MonoBehaviour
{
    public Blackboard board = new Blackboard();
    public Transform[] waypoints;
    public Transform safepoint;
    public float patrolspeed = 3.5f;
    public float chasespeed = 6f;
    public float viewradius = 12f;
    public float viewangle = 120f;
    public float attackrange = 1.8f;
    public float idledur = 2f;
    public float healthreshold = 35f;
    public float healrate = 25f;
    public LayerMask targetlayer;
    public LayerMask obstacleLayer;

    private Btnode main_node;

    void Start()
    {
        BuildTree();
    }

    // builds behaviour tree: retreat > combat > idle > patrol for prioirty
    void BuildTree()
    {
        // health low = go to safe point
        Sequence retreatSeq = new Sequence(new List<Btnode>
        {
            new Conditionnode(() => board.health <= healthreshold),
            new Actionnode(Retreatheal) // to do reatrathael
        });

        Sequence attackSeq = new Sequence(new List<Btnode>
        {
            new Conditionnode(() => board.target != null && Flatdist(transform.position, board.target.position) <= attackrange), // to do
            new Actionnode(Attack)
        });

        // checks if target exists, then attacks or chases
        Sequence combatSeq = new Sequence(new List<Btnode>
        {
            new Inverter(new Conditionnode(() => board.target == null)),
            new Selector(new List<Btnode>
            {
                attackSeq,
                new Actionnode(Chase)
            })
        });


        Sequence idleSeq = new Sequence(new List<Btnode>
        {
            new Conditionnode(() => board.isIdle),
            new Actionnode (Idle)
        });

        main_node = new Selector(new List<Btnode>
        {
            retreatSeq,
            combatSeq,
            idleSeq,
            new Actionnode(Patrol)
        });
    }

    // h key damages npc (to show off retreat), also calls sense to find target and ticks tree
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            board.health = Mathf.Max(0, board.health - 40f);
        }
        SenseTarget(); // placehplder
        main_node.Evaluate();
    }

    void SenseTarget()
    {
        board.target = null;
        float closestDist = Mathf.Infinity;

        // updates the current target based on if its occluded and in the FOV/range

        Collider[] hits = Physics.OverlapSphere(transform.position, viewradius, targetlayer);
        foreach (Collider c in hits)
        {
            Vector3 toTarget = c.transform.position - transform.position;
            toTarget.y = 0;
            float dist = toTarget.magnitude;

            if (Vector3.Angle(transform.forward, toTarget.normalized) < viewangle * 0.5f)
            {
                if (!Physics.Raycast(transform.position, toTarget.normalized, dist, obstacleLayer))
                {
                    if (dist < closestDist)
                    {
                        closestDist = dist;
                        board.target = c.transform;
                    }
                }
            }
        }
    }

    // ignore y axis
    float Flatdist(Vector3 a, Vector3 b)
    {
        a.y = b.y = 0;
        return Vector3.Distance(a, b);
    }

    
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

    // run to safe point and regen health
    Nodestate Retreatheal()
    {
        board.currentAction = "Reteating/Healiing";
        if (safepoint != null && Flatdist(transform.position, safepoint.position) > 0.5f)
        {
            MoveTowards(safepoint.position, chasespeed);
            return Nodestate.Running;
        }
        board.health = Mathf.Min(board.maxHealth, board.health + healrate * Time.deltaTime);
        return board.health >= board.maxHealth ? Nodestate.Succeeded : Nodestate.Running;
    }

    // destroys target, clears ref
    Nodestate Attack()
    {
        board.currentAction = "Attack";
        if (board.target != null)
        {
            Destroy(board.target.gameObject);
            board.target = null;
        }
        return Nodestate.Succeeded;
    }

    Nodestate Chase()
    {
        board.currentAction = "Chase";
        MoveTowards(board.target.position, chasespeed);
        return Nodestate.Running;
    }

    // waits at waypoint for duration
    Nodestate Idle()
    {
        board.currentAction = "Idle";
        board.idleTimer += Time.deltaTime;
        if (board.idleTimer >= idledur)
        {
            board.idleTimer = 0f;
            board.isIdle = false;
            return Nodestate.Succeeded;
        }
        return Nodestate.Running;
    }

    // walks between waypoints, goes idle when arrives at one
    Nodestate Patrol()
    {
        board.currentAction = "Patrol";
        if (waypoints.Length == 0) return Nodestate.Fail;
        Vector3 waypoint = waypoints[board.currentWaypoint].position;
        MoveTowards(waypoint, patrolspeed);

        if (Flatdist(transform.position, waypoint) < 0.5f)
        {
            board.currentWaypoint = (board.currentWaypoint + 1) % waypoints.Length;
            board.isIdle = true;
        }
        return Nodestate.Running;
    }

    // to show npc fov / stats / target (taken from task2)
    private void OnDrawGizmos()
    {
        // draw FOV & attack range, line to waypoint and display states as text
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewradius);

        Vector3 leftDir = Quaternion.Euler(0, -viewangle * 0.5f, 0) * transform.forward;
        Vector3 rightDir = Quaternion.Euler(0, viewangle * 0.5f, 0) * transform.forward;
        Gizmos.DrawLine(transform.position, transform.position + leftDir * viewradius);
        Gizmos.DrawLine(transform.position, transform.position + rightDir * viewradius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackrange);

        if (board.target != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, board.target.position);
        }

        if (board.currentAction == "Patrol" && waypoints.Length > 0)
        {
            Debug.DrawLine(transform.position, waypoints[board.currentWaypoint].position, Color.green);
        }

#if UNITY_EDITOR
        UnityEditor.Handles.Label(
            transform.position + Vector3.up * 2f,
            $"Action: {board.currentAction}\nHealth: {board.health}\nTarget: {(board.target == null ? "None" : "Found")}"
        );
#endif
    }

}



// base node class for custom framework
public abstract class Btnode
{
    public abstract Nodestate Evaluate(); 
}

// runs children in order til one succedds or is running
public class Selector : Btnode
{
    private List<Btnode> children;
    public Selector (List<Btnode> children) => this.children = children;

    public override Nodestate Evaluate()
    {
        foreach (Btnode child in children)
        {
            Nodestate result = child.Evaluate();
            if (result != Nodestate.Fail) return result;
        }
        return Nodestate.Fail;
    }
}

// runs children in order til one fails or is running
public class Sequence : Btnode
{
    private List<Btnode> children;
    public Sequence(List<Btnode> children) => this.children=children;

    public override Nodestate Evaluate()
    {
            foreach (Btnode child in children)
        {
            Nodestate result = child.Evaluate();
            if (result != Nodestate.Succeeded) return result;
        }
            return Nodestate.Succeeded;
    }
}

// flips succed and fail around
public class Inverter : Btnode
{
    private Btnode child;
    public Inverter (Btnode child) => this.child = child;

    public override Nodestate Evaluate()
    {
        Nodestate result = child.Evaluate();
        if (result == Nodestate.Succeeded) return Nodestate.Fail; 
        if (result == Nodestate.Fail) return Nodestate.Succeeded;
        return Nodestate.Running;
    }
}

// leaf nodes via func so no seperate class needed for every action
public class Conditionnode : Btnode
{
    private Func<bool> check;
    public Conditionnode (Func<bool> check) => this.check = check;
    public override Nodestate Evaluate() => check() ? Nodestate.Succeeded : Nodestate.Fail;
}

public class Actionnode : Btnode
{
    private Func<Nodestate> action;
    public Actionnode(Func<Nodestate> action) => this.action = action;
    public override Nodestate Evaluate() => action();
}

// stores shared data all nodes can modify
[Serializable]
public class Blackboard
{
    public Transform target;
    public float health = 100f;
    public float maxHealth = 100f;
    public int currentWaypoint = 0;
    public float idleTimer = 0f;
    public bool isIdle = false;
    public string currentAction = "None";
}