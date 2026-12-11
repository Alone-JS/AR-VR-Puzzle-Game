using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class YellowDoor : MonoBehaviour
{
    [Min(0.1f)] public float loweredDistance = 3f;
    [Min(0.1f)] public float movementSpeed = 2f;
    [Min(0f)] public float raisedHoldTime = 1.2f;
    [Min(0f)] public float loweredHoldTime = 1.2f;
    public float phaseOffset;

    Vector3 raisedPosition;
    float elapsed;

    void Awake()
    {
        raisedPosition = transform.position;
        GetComponent<BoxCollider>().isTrigger = false;
    }

    void Update()
    {
        float travelTime = loweredDistance / movementSpeed;
        float cycle = raisedHoldTime + travelTime + loweredHoldTime + travelTime;
        elapsed = (elapsed + Time.deltaTime) % cycle;
        float time = (elapsed + phaseOffset) % cycle;

        float drop;
        if (time < raisedHoldTime) drop = 0f;
        else if (time < raisedHoldTime + travelTime)
            drop = (time - raisedHoldTime) * movementSpeed;
        else if (time < raisedHoldTime + travelTime + loweredHoldTime)
            drop = loweredDistance;
        else
            drop = loweredDistance - (time - raisedHoldTime - travelTime - loweredHoldTime) * movementSpeed;

        transform.position = raisedPosition + Vector3.down * drop;
    }
}
