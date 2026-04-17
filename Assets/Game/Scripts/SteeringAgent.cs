using System.Collections.Generic;
using UnityEngine;

public class SteeringAgent : MonoBehaviour
{
    public enum SummingMethod
    {
        WeightedAverage,
        Prioritized,
    };
    public SummingMethod summingMethod = SummingMethod.WeightedAverage;

    public float mass = 1.0f;
    public float maxSpeed = 1.0f;
    public float maxForce = 1.0f;

    public Vector3 velocity = Vector3.zero;

    private List<SteeringBehaviourBase> steeringBehaviours = new List<SteeringBehaviourBase>();

    public float angularDampeningTime = 5.0f;
    public float deadZone = 10.0f;

    public bool reachedGoal;

    private Vector3 CalculateSteeringForce()
    {
        Vector3 totalForce = Vector3.zero;
        foreach (SteeringBehaviourBase behaviour in steeringBehaviours)
        {
            if (behaviour.enabled)
            {
                switch (summingMethod)
                {
                    case SummingMethod.WeightedAverage:
                        totalForce = totalForce + (behaviour.CalculateForce() * behaviour.weight);
                        totalForce = Vector3.ClampMagnitude(totalForce, maxForce);
                        break;

                    case SummingMethod.Prioritized:
                        Vector3 steeringForce = (behaviour.CalculateForce() * behaviour.weight);
                        if (!AccumulateForce(totalForce, steeringForce))
                        {
                            return totalForce;
                        }
                        break;
                }
            }
        }
        return totalForce;
    }

    private bool AccumulateForce(Vector3 RunningTot, Vector3 ForceToAdd)
    {
        //calculate how much steering force the vehicle has used so far
        float MagnitudeSoFar = RunningTot.magnitude;
        //calculate how much steering force remains to be used by this vehicle
        float MagnitudeRemaining = maxForce - MagnitudeSoFar;

        //return false if there is no more force left to use
        if (MagnitudeRemaining <= 0.0)
        {
            return false;
        }

        //calculate the magnitude of the force we want to add
        float MagnitudeToAdd = ForceToAdd.magnitude;
        //if the magnitude of the sum of ForceToAdd and the running total
        //does not exceed the maximum force available to this vehicle, just
        //add together. Otherwise add as much of the ForceToAdd vector is
        //possible without going over the max.
        if (MagnitudeToAdd < MagnitudeRemaining)
        {
            RunningTot = RunningTot + ForceToAdd;
        }
        else
        {
            //add it to the steering force
            RunningTot = RunningTot + (ForceToAdd.normalized * MagnitudeRemaining);
        }
        return true;
    }

    private void Start()
    {
        steeringBehaviours.AddRange(GetComponentsInChildren<SteeringBehaviourBase>());
        foreach (SteeringBehaviourBase behaviour in steeringBehaviours)
        {
            behaviour.steeringAgent = this;
        }
    }

    private void Update()
    {
        Vector3 steeringForce = CalculateSteeringForce();

        if (reachedGoal)
        {
            velocity = Vector3.zero;
        }
        else
        {
            steeringForce.y = 0.0f;

            // Get Acceleration
            Vector3 acceleration = steeringForce / mass;

            // Update Velocity
            velocity = velocity + (acceleration * Time.deltaTime);

            //Ensure velocity does not exceed max speed
            velocity = Vector3.ClampMagnitude(velocity, maxSpeed);

            // Update Position
            transform.position += (velocity * Time.deltaTime);
        }

        if (velocity.magnitude > 0.0f)
        {
            float angle = Vector3.Angle(transform.forward, velocity);
            if (Mathf.Abs(angle) <= deadZone)
            {
                transform.LookAt(transform.position + velocity);
            }
            else
            {
                transform.rotation = Quaternion.Slerp(transform.rotation,
                                                      Quaternion.LookRotation(velocity),
                                                      Time.deltaTime * angularDampeningTime);
            }
        }
    }
}
