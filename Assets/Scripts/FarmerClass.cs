using UnityEngine;
using UnityEngine.AI;

public class FarmerClass : MonoBehaviour
{
    private NavMeshAgent agent;

    [Tooltip("Drag the Chicken GameObject here in the Inspector")]
    [SerializeField]
    private GameObject target;

    void Awake()
    {
        // Get the NavMeshAgent component attached to this GameObject
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        // If we have a target (the Chicken), constantly update our destination to its position
        if (target != null)
        {
            agent.SetDestination(target.transform.position);
        }
    }
}