using UnityEngine;

public class FleeSteeringBehaviour : SteeringBehaviourBase
{
    public Transform enemyTarget;
    public float fleeDistance = 5.0f;
    private Vector3 desiredVelocity;
    private bool showGizmoArrows = true;

    public override Vector3 CalculateForce()
    {
        if (enemyTarget != null)
        {
            target = enemyTarget.position;
        }
        else
        {
            CheckMouseInput();
        }

        float distance = (transform.position - target).magnitude;
        if (distance > fleeDistance)
        {
            showGizmoArrows = false;
            return Vector3.zero; // No need to flee if we're far enough
        }

        showGizmoArrows = true;

        desiredVelocity = (transform.position - target).normalized;
        desiredVelocity *= steeringAgent.maxSpeed;
        return (desiredVelocity - steeringAgent.velocity);
    }

    private void OnDrawGizmos()
    {
        if (showGizmoArrows == false)
        {
            return;
        }

        if (steeringAgent != null)
        {
            DebugExtension.DebugArrow(transform.position, desiredVelocity, Color.red);
            DebugExtension.DebugArrow(transform.position, steeringAgent.velocity, Color.blue);
        }
        DebugExtension.DebugPoint(target, Color.magenta);
    }
}
