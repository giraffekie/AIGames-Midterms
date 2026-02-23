using UnityEngine;
using UnityEngine.AI;

public class LeaderAI : MonoBehaviour
{
    private NavMeshAgent agent;
    private Vector3 roamCenter;
    private float directionTimer;
    private Transform player;
    private bool isChasing = false;
    private bool isFleeing = false;
    
    [Header("Roam Settings")]
    public float roamRadius = 20f;
    public float roamSpeed = 10f;
    public float directionChangeInterval = 4f;
    
    [Header("Follower Settings")]
    public Material followerMaterial;
    
    [Header("Combat Behavior")]
    public float chaseRange = 20f;
    public float fleeRange = 25f;
    public float chaseSpeed = 15f;
    public float fleeSpeed = 18f;
    public int followerAdvantageThreshold = 2;
    
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        roamCenter = transform.position;
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        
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
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
            if (player == null) return;
        }
        
        FollowerCounter myCounter = GetComponent<FollowerCounter>();
        FollowerCounter playerCounter = player.GetComponent<FollowerCounter>();
        
        if (myCounter != null && playerCounter != null)
        {
            int myFollowers = myCounter.GetFollowerCount();
            int playerFollowers = playerCounter.GetFollowerCount();
            
            float distanceToPlayer = Vector3.Distance(transform.position, player.position);
            
            if (myFollowers >= playerFollowers + followerAdvantageThreshold && distanceToPlayer < chaseRange)
            {
                ChasePlayer();
                return;
            }
            else if (playerFollowers >= myFollowers + followerAdvantageThreshold && distanceToPlayer < fleeRange)
            {
                FleeFromPlayer();
                return;
            }
        }
        
        if (isChasing || isFleeing)
        {
            isChasing = false;
            isFleeing = false;
            agent.speed = roamSpeed;
            SetNewRoamDestination();
            directionTimer = directionChangeInterval;
        }
        
        Roam();
    }
    
    void ChasePlayer()
    {
        isChasing = true;
        isFleeing = false;
        agent.speed = chaseSpeed;
        agent.SetDestination(player.position);
    }
    
    void FleeFromPlayer()
    {
        isChasing = false;
        isFleeing = true;
        agent.speed = fleeSpeed;
        
        Vector3 fleeDirection = transform.position - player.position;
        fleeDirection.Normalize();
        
        Vector3 fleePosition = transform.position + fleeDirection * fleeRange;
        
        NavMeshHit hit;
        if (NavMesh.SamplePosition(fleePosition, out hit, fleeRange, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
        else
        {
            agent.SetDestination(transform.position + fleeDirection * 10f);
        }
    }
    
    void Roam()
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