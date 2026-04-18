using UnityEngine;
using UnityEngine.UIElements;

public class Barrel : Entity // INHERITANCE
{
    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // POLYMORPHISM
    public override void MoveForward()
    {
        rb.AddForce(Vector3.forward*400*Speed);
    }

    public override void MoveBackward()
    {
        rb.AddForce(Vector3.back * 400 * Speed);
    }
}
