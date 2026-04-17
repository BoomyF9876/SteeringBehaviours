using UnityEngine;
using UnityEngine.InputSystem;

public abstract class SteeringBehaviourBase : MonoBehaviour
{
    public float weight = 1.0f;
    public Vector3 target = Vector3.zero;
    public bool useMouseInput = true;
    protected bool mouseClicked = false;

    protected void CheckMouseInput()
    {
        mouseClicked = false;
        if (Mouse.current.leftButton.isPressed && useMouseInput)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, 100))
            {
                target = hit.point;
                mouseClicked = true;
            }
        }
    }

    public abstract Vector3 CalculateForce();

    [HideInInspector] public SteeringAgent steeringAgent;
}
