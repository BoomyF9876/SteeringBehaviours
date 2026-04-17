using UnityEngine;

public class ArriveSteeringBehaviour : SeekSteeringBehaviour
{
    public float slowDownDistance = 1.0f;
    public float stoppingDistance = 0.1f;

    public override Vector3 CalculateForce()
    {
        CheckMouseInput();
        Vector3 toTarget = target - steeringAgent.transform.position;

        float distance = toTarget.magnitude;

        steeringAgent.reachedGoal = false;
        if (distance > slowDownDistance)
        {
            return base.CalculateForce();
        }
        else if (distance > stoppingDistance && distance <= slowDownDistance)
        {
            toTarget.Normalize();

            float speed = steeringAgent.maxSpeed * (distance / slowDownDistance);
            speed = (speed < steeringAgent.maxSpeed ? speed : steeringAgent.maxSpeed);
            desiredVelocity = (speed / distance) * toTarget;
            return desiredVelocity - steeringAgent.velocity;

        }

        steeringAgent.reachedGoal = true;
        return Vector3.zero;
    }

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        DebugExtension.DebugCircle(target, Vector3.up, Color.red, slowDownDistance);
    }
}
