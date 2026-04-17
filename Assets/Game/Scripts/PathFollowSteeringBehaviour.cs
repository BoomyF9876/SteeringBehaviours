using UnityEngine;
using UnityEngine.AI;

public class PathFollowSteeringBehaviour : ArriveSteeringBehaviour
{
    public float waypointDistance = 0.5f;
    public int currentWaypointIndex = 0;
    private NavMeshPath path;

}
