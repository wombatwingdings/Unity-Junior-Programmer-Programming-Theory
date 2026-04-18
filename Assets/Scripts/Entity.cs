using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    private float speed = 1.0f;
    private string entityName;
    protected bool forwards = true;

    // ENCAPSULATION
    public float Speed {
        get { return speed; }
        set {
            if (value < 0 || value > 100)
            {
                Debug.Log("Speed out of range");
                throw new System.Exception("Speed out of range");
            }
            speed = value;
        }
    }

    // ENCAPSULATION
    public string Name
    {
        get { return entityName; }
        set {
            if (string.IsNullOrEmpty(value) || value.IndexOfAny("!\"%^&*{}[]#~".ToCharArray())>=0 || value.Length>32)
            {
                throw new System.Exception("Invalid name");
            }
            entityName = value;
        }
    }
    protected float movingTime = 0f;

    // POLYMORPHISM
    public abstract void MoveForward();
    public abstract void MoveBackward();
    protected Entity()
    {
    }
    public virtual void Update()
    {
    }
}
