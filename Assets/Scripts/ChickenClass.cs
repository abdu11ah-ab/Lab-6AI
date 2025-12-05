using UnityEngine;
using UnityEngine.AI;

public class ChickenClass : MonoBehaviour
{
    private NavMeshAgent agent;

    // Optional: Keep track of the debug sphere to destroy old ones so the scene doesn't get cluttered
    private GameObject lastDebugPoint;

    void Awake()
    {
        // Get the NavMeshAgent component attached to this GameObject
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        // Check if the primary mouse button (left click) was released
        if (Input.GetMouseButtonUp(0))
        {
            // Create a ray from the camera through the mouse cursor position
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            // Perform the raycast
            if (Physics.Raycast(ray, out hit))
            {
                // 1. Tell the agent to move to the hit point
                agent.SetDestination(hit.point);

                // 2. Visual Debugging: Create a primitive to show where we clicked
                // (Per lab instructions: "Create a Primitive Object at the hit point")
                if (lastDebugPoint != null) Destroy(lastDebugPoint); // Cleanup previous point

                lastDebugPoint = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                lastDebugPoint.transform.position = hit.point;
                lastDebugPoint.transform.localScale = Vector3.one * 0.5f;

                // Remove the collider from the debug sphere so it doesn't block navigation
                Destroy(lastDebugPoint.GetComponent<Collider>());

                // Optional: color it red for visibility
                lastDebugPoint.GetComponent<Renderer>().material.color = Color.red;
            }
        }
    }
}