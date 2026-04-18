using UnityEngine;

public class Vehicle : Entity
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

    protected void ProcessDrive()
    {
        if (movingTime > 0)
        {
            transform.Translate(Vector3.forward * Time.deltaTime * Speed);
            movingTime -= Time.deltaTime;
            if (movingTime <= 0f)
            {
                Stop();
            }
        }
    }

    public void Drive()
    {
        Debug.Log("Vehicle is driving");
        movingTime = 2f;
    }

    public void Stop()
    {
        Debug.Log("Vehicle stop");
    }

    public override void MoveForward()
    {
        Drive();
    }
}
