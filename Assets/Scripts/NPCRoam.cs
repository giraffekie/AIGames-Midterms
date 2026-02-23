using UnityEngine;
using UnityEngine.AI;

public class NPCRoam : MonoBehaviour
{
    private NavMeshAgent agent;
    private Renderer rend;
    private Transform targetLeader;
    private bool isFollowing = false;
    private Material originalMaterial;
    private Vector3 roamCenter;
    private bool isPlayerLeader;
    
    [Header("Roam Settings")]
    public float roamRadius = 15f;
    public float roamSpeed = 8f;
    public float directionChangeInterval = 3f;
    private float directionTimer;
    
    [Header("Detection Settings")]
    public float detectionRange = 15f;
    public float followSpeed = 15f;
    public Material playerFollowMaterial;
    
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        rend = GetComponent<Renderer>();
        roamCenter = transform.position;
        
        if (rend != null)
        {
            originalMaterial = rend.material;
        }
        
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
        if (!isFollowing)
        {
            agent.speed = roamSpeed;
            
            directionTimer -= Time.deltaTime;
            if (directionTimer <= 0f || agent.remainingDistance <= agent.stoppingDistance)
            {
                SetNewRoamDestination();
                directionTimer = directionChangeInterval;
            }
            
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            GameObject[] leaders = GameObject.FindGameObjectsWithTag("Leader");
            
            float playerDistance = player != null ? Vector3.Distance(transform.position, player.transform.position) : Mathf.Infinity;
            
            float closestLeaderDistance = Mathf.Infinity;
            Transform closestLeader = null;
            
            foreach (GameObject leader in leaders)
            {
                float dist = Vector3.Distance(transform.position, leader.transform.position);
                if (dist < closestLeaderDistance)
                {
                    closestLeaderDistance = dist;
                    closestLeader = leader.transform;
                }
            }
            
            if (player != null && playerDistance < detectionRange)
            {
                if (closestLeader != null && closestLeaderDistance < playerDistance && closestLeaderDistance < detectionRange)
                {
                    StartFollowing(closestLeader, false);
                }
                else
                {
                    StartFollowing(player.transform, true);
                }
            }
            else if (closestLeader != null && closestLeaderDistance < detectionRange)
            {
                StartFollowing(closestLeader, false);
            }
        }
        else
        {
            agent.speed = followSpeed;
            
            if (targetLeader != null)
            {
                agent.SetDestination(targetLeader.position);
            }
            else
            {
                StopFollowing();
            }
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
    
    void StartFollowing(Transform leader, bool isPlayer)
    {
        if (isFollowing)
        {
            if (targetLeader != null)
            {
                FollowerCounter followerCounter = targetLeader.GetComponent<FollowerCounter>();
                if (followerCounter != null)
                {
                    followerCounter.RemoveFollower();
                }
            }
        }
        
        isFollowing = true;
        targetLeader = leader;
        isPlayerLeader = isPlayer;
        agent.stoppingDistance = 3f;
        
        FollowerCounter newFollowerCounter = leader.GetComponent<FollowerCounter>();
        if (newFollowerCounter == null)
        {
            newFollowerCounter = leader.gameObject.AddComponent<FollowerCounter>();
        }
        newFollowerCounter.AddFollower();
        
        if (rend != null)
        {
            if (isPlayer && playerFollowMaterial != null)
            {
                rend.material = playerFollowMaterial;
            }
            else if (!isPlayer)
            {
                LeaderAI leaderAI = leader.GetComponent<LeaderAI>();
                if (leaderAI != null && leaderAI.followerMaterial != null)
                {
                    rend.material = leaderAI.followerMaterial;
                }
            }
        }
    }
    
    void StopFollowing()
    {
        if (isFollowing && targetLeader != null)
        {
            FollowerCounter followerCounter = targetLeader.GetComponent<FollowerCounter>();
            if (followerCounter != null)
            {
                followerCounter.RemoveFollower();
            }
        }
        
        isFollowing = false;
        targetLeader = null;
        agent.stoppingDistance = 2f;
        roamCenter = transform.position;
        
        if (rend != null && originalMaterial != null)
        {
            rend.material = originalMaterial;
        }
        
        SetNewRoamDestination();
        directionTimer = directionChangeInterval;
    }
    
    void OnDestroy()
    {
        if (isFollowing && targetLeader != null)
        {
            FollowerCounter followerCounter = targetLeader.GetComponent<FollowerCounter>();
            if (followerCounter != null)
            {
                followerCounter.RemoveFollower();
            }
        }
    }
}