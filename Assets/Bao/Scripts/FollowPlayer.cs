using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class FollowPlayer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Target")]
    public Transform player;

    [Header("Settings")]
    public float stoppingDistance = 2.0f;

    private NavMeshAgent agent;
    private Animator animator;
    
    
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        agent.stoppingDistance = stoppingDistance;
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null || !agent.isOnNavMesh) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if(distance <= stoppingDistance)
        {
            agent.isStopped = true;
            agent.updateRotation = false;
        }
        else
        {
            agent.isStopped = false;
            agent.updateRotation = true;

            // Dis au NavMeshAgent de bouger vers le player
            agent.SetDestination(player.position);
        }

        
        agent.SetDestination(player.position);

        // Mis à jour de la vitesse du animator pour que les animations match le mouvement
        if(animator != null)
        {
            float currentSpeed = agent.velocity.magnitude;
            animator.SetFloat("Speed", currentSpeed);
        }
    
    }
}
