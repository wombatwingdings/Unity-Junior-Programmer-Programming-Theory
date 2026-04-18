using UnityEngine;

public class Vehicle : Entity // INHERITANCE
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    override public void Update()
    {
        ProcessDrive();
    }

    // ABSTRACTION
    protected void ProcessDrive()
    {
        if (movingTime > 0)
        {
            Vector3 dir = Vector3.forward;
            if (!forwards)
            {
                dir = Vector3.back;
            }
            transform.Translate(dir * Time.deltaTime * Speed);
            movingTime -= Time.deltaTime;
            if (movingTime <= 0f)
            {
                Stop();
            }
        }
    }

    public void Drive(bool fwd)
    {
        Debug.Log("Vehicle is driving");
        movingTime = 2f;
        forwards = fwd;
    }

    public void Stop()
    {
        Debug.Log("Vehicle stop");
    }

    // POLYMORPHISM
    public override void MoveForward()
    {
        Drive(true);
    }

    public override void MoveBackward()
    {
        Drive(false);
    }
}
