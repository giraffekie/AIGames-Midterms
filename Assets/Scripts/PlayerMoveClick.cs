using UnityEngine;
using UnityEngine.AI;

public class PlayerController : MonoBehaviour
{
    private NavMeshAgent agent;
    private Rigidbody rb;
    
    [Header("Movement Settings")]
    public float moveSpeed = 20f;
    
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();
        
        if (agent != null)
        {
            agent.speed = moveSpeed;
            agent.acceleration = 10000f;
            agent.angularSpeed = 10000f;
            agent.stoppingDistance = 0.1f;
            agent.autoBraking = true;
            agent.autoTraverseOffMeshLink = false;
            agent.updateRotation = false;
            agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
        }
        
        if (rb != null)
        {
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }
    }
    
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(horizontal, 0f, vertical);

        if (movement.sqrMagnitude > 0.01f)
        {
            movement.Normalize();

            Vector3 moveDirection = movement * moveSpeed;

            agent.Move(moveDirection * Time.deltaTime);
        }
        else
        {
            agent.velocity = Vector3.zero;
            agent.nextPosition = transform.position;
        }
    }
}