using Unity.Mathematics;
using UnityEngine;

public class GoalSphere : MonoBehaviour
{

    void Update()
    {
        
        transform.Rotate(300 * Time.deltaTime, 0f, 0f, Space.Self); // Rotates relative to itself

        transform.Rotate(0f, 100 * Time.deltaTime, 0f, Space.World);// Rotates relative to the world
    }
}
