using UnityEngine;
using UnityEngine.AI;
public class CactusEnemy : EnemyBase
{
    [SerializeField] Transform patrollPointA, patrollPointB;

    [SerializeField] float arrivalDistance = 0.5f;
    private Transform currentTarget;

    private void Awake()
    {
        currentTarget = patrollPointA;
    }

    private void Update()
    {
        Patrol();
    }

    private void Patrol()
    {
        if (patrollPointA == null || patrollPointB == null)
            return;

        if (agent == null || !agent.isOnNavMesh)
            return;

        if (currentTarget == null)
            currentTarget = patrollPointA;

        agent.isStopped = false;

        // Move towards the current patrol point
        agent.SetDestination(currentTarget.position);

        // Check if the enemy has reached its destination
        if (!agent.pathPending &&
            agent.remainingDistance <= arrivalDistance)
        {
            // Switch between Point A and Point B
            currentTarget = currentTarget == patrollPointA ? patrollPointB : patrollPointA;

            agent.SetDestination(currentTarget.position);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (patrollPointA == null || patrollPointB == null)
            return;

        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(patrollPointA.position, 0.3f);
        Gizmos.DrawWireSphere(patrollPointB.position, 0.3f);

        Gizmos.DrawLine(patrollPointA.position, patrollPointB.position);
    }
}
