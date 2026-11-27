// Asg 1 Task 1 | CET2000
using UnityEngine;

public class TractorAgent : MonoBehaviour
{
    public float maxSpeed = 5f;
    public float steerForce = 30f;
    public float viewRadius = 15f;
    public float viewAngle = 170f;
    public float harvestRange = 2f;
    public LayerMask obstacleLayer;
    public LayerMask cropLayer;
    public int cropsHarvested;
    public float obstacleRayDist = 4f;
    public float seekWeight = 2f;
    public float wanderWeight = 0.6f;
    public float avoidWeight = 2f;
    public float distanceTravelled;
    public int speed;

    private bool shouldHarvest;
    private Transform targetCrop;
    private Rigidbody rb;
    private Vector3 avoidDir;
    private Vector3 wanderDir;
    private Vector3 lastPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        wanderDir = transform.forward;
        lastPosition = transform.position;
    }

    void FixedUpdate()
    {
        Sense();
        Act(Think());

        distanceTravelled += Vector3.Distance(transform.position, lastPosition);
        lastPosition = transform.position;
        speed = Mathf.RoundToInt(rb.linearVelocity.magnitude);
    }

    void Sense()
    {
        targetCrop = null;
        avoidDir = Vector3.zero;
        float closestDist = Mathf.Infinity;

        // grab nearby crops and loop through each and check occlusion/in field of view
        Collider[] crops = Physics.OverlapSphere(transform.position, viewRadius, cropLayer);
        foreach (Collider c in crops)
        {
            Vector3 dir = (c.transform.position - transform.position).normalized;
            float dist = Vector3.Distance(transform.position, c.transform.position);

            if (Vector3.Angle(transform.forward, dir) < viewAngle * 0.5f)
            {
                if (!Physics.Raycast(transform.position, dir, dist, obstacleLayer))
                {
                    if (dist < closestDist)
                    {
                        closestDist = dist;
                        targetCrop = c.transform;
                    }
                }
            }
        }

        // check for obstacles
        float[] angles = { 0f, -35f, 35f };
        foreach (float angle in angles)
        {
            Vector3 rayDir = Quaternion.Euler(0, angle, 0) * transform.forward;
            if (Physics.Raycast(transform.position, rayDir, out RaycastHit hit, obstacleRayDist, obstacleLayer))
            {
                float urgency = 1f - (hit.distance / obstacleRayDist);
                avoidDir += hit.normal * urgency;
            }
        }
        avoidDir.y = 0;
        if (targetCrop != null)
            Debug.DrawLine(transform.position, targetCrop.position, Color.green);
    }

    Vector3 Think()
    {
        shouldHarvest = false;
        Vector3 primarySteer = Vector3.zero;
        if (targetCrop != null)
        {
            if (Vector3.Distance(transform.position, targetCrop.position) <= harvestRange)
            {
                shouldHarvest = true;
                return Vector3.zero;
            }

            primarySteer = (((targetCrop.position - transform.position).normalized * maxSpeed) - rb.linearVelocity) * seekWeight;
            // return ((targetCrop.position - transform.position).normalized * maxSpeed) - rb.linearVelocity;
        }

        else
        {
            wanderDir = Quaternion.Euler(0, Random.Range(-15f, 15f), 0) * wanderDir;
            primarySteer = ((wanderDir.normalized * (maxSpeed * 0.7f)) - rb.linearVelocity) * wanderWeight;
        }
        
        Vector3 avoidSteer = avoidDir.normalized * maxSpeed * avoidWeight;
        Vector3 totalSteer = primarySteer + avoidSteer;
        totalSteer.y = 0;
        return totalSteer;
    }

    void Act(Vector3 steering)
    {
        // add force & speed cap & face move dir
        rb.AddForce(Vector3.ClampMagnitude(steering, steerForce), ForceMode.Acceleration);

        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxSpeed);
        }

        if (rb.linearVelocity.sqrMagnitude > 0.1f)
        {
            transform.forward = rb.linearVelocity.normalized;
        }

        if (shouldHarvest)
        {
            // harvests crops in range when one is targeted in the harvest range
            Collider[] inRange = Physics.OverlapSphere(transform.position, harvestRange, cropLayer);
            foreach (Collider c in inRange)
            {
                Destroy(targetCrop.gameObject);
                cropsHarvested++;
            }
            targetCrop = null;
            shouldHarvest = false;
        }
    }

    void OnDisable()
    {
        // output overall stats
        float distPerCrop = cropsHarvested > 0 ? distanceTravelled / cropsHarvested : 0f;
        Debug.Log($"Crops: {cropsHarvested} | Distance: {distanceTravelled:F2}m | Dist/Crop: {distPerCrop:F2}m");
    }
}