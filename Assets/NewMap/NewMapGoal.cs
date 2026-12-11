using UnityEngine;
public class NewMapGoal : MonoBehaviour
{
    bool complete;
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        complete = true;
        var movement = other.GetComponent<PlayerController>();
        if (movement != null) movement.enabled = false;
        var body = other.GetComponent<Rigidbody>();
        if (body != null) body.linearVelocity = Vector3.zero;
    }
    void OnGUI()
    {
        GUI.Box(new Rect(12,12,290,32), complete ? "Maze complete!" : "W A S D: Move | Reach the white cube");
    }
}
