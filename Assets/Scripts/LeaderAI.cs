using UnityEngine;
using UnityEngine.AI;

public class LeaderAI : MonoBehaviour
{
    private NavMeshAgent agent;
    private Vector3 roamCenter;
    private float directionTimer;
    
    [Header("Roam Settings")]
    public float roamRadius = 20f;
    public float roamSpeed = 10f;
    public float directionChangeInterval = 4f;
    
    [Header("Follower Settings")]
    public Material followerMaterial;
    
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        roamCenter = transform.position;
        
        if (agent != null)
        {
            agent.speed = roamSpeed;
            agent.acceleration = 10000f;
            agent.angularSpeed = 10000f;
            agent.stoppingDistance = 2f;
            agent.autoBraking = true;
            agent.autoTraverseOffMeshLink = false;
            agent.updateRotation = false;
        }
        
        SetNewRoamDestination();
        directionTimer = directionChangeInterval;
    }
    
    void Update()
    {
        directionTimer -= Time.deltaTime;
        
        if (directionTimer <= 0f || agent.remainingDistance <= agent.stoppingDistance)
        {
            SetNewRoamDestination();
            directionTimer = directionChangeInterval;
        }
    }
    
    void SetNewRoamDestination()
    {
        Vector3 randomDirection = Random.insideUnitSphere * roamRadius;
        randomDirection += roamCenter;
        
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, roamRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }
}