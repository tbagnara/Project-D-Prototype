using Unity.Mathematics;
using UnityEngine;

public class GoalSphere : MonoBehaviour
{
    // Orb rotation script
    void Update()
    {
        transform.Rotate(300 * Time.deltaTime, 0f, 0f, Space.Self); // Rotates relative to itself using Space.self
        transform.Rotate(0f, 100 * Time.deltaTime, 0f, Space.World); // Rotates relative to the world using Space.World
    }
}
