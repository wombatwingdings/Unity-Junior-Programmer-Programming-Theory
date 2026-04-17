using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    protected float movingTime = 0f;
    protected float speed = 1.0f;
    public abstract void MoveForward();
    protected Entity()
    {
    }
    public virtual void Update()
    {
    }
}
