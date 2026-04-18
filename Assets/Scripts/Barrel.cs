using UnityEngine;

public class Barrel : Entity
{
    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public override void MoveForward()
    {
        rb.AddForce(Vector3.forward*400*Speed);
    }
}
