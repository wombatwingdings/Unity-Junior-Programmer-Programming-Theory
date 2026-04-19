using UnityEngine;

public class Powered : Entity // INHERITANCE
{
    protected float movingTime = 0f;

    public override void Update()
    {
        ProcessPowered();
    }

    // ABSTRACTION
    private void ProcessPowered()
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
                Stopped();
            }
        }
    }

    private void StartMove(bool fwd)
    {
        movingTime = 2f;
        forwards = fwd;
    }

    protected virtual void Stopped()
    {
        movingTime = 0f;
    }

    // POLYMORPHISM
    public override void MoveForward()
    {
        StartMove(true);
    }

    public override void MoveBackward()
    {
        StartMove(false);
    }
}
