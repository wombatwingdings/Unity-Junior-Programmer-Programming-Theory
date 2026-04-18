using System.Runtime.CompilerServices;
using UnityEngine;

public class Person : Entity
{
    private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    override public void Update()
    {
        ProcessWalk();
    }

    protected void ProcessWalk()
    {
        if (movingTime > 0)
        {
            transform.Translate(Vector3.forward * Time.deltaTime * Speed);
            movingTime -= Time.deltaTime;
            if (movingTime <= 0f)
            {
                StopWalk();
            }
        }

    }

    protected void StopWalk()
    {
        movingTime = 0f;
        animator.SetFloat("Speed_f", 0);
    }

    protected void StartWalk()
    {
        movingTime = 3f;
        animator.SetFloat("Speed_f", 0.5f);
    }

    public override void MoveForward()
    {
        Debug.Log("Move fwd");
        StartWalk();
    }
}
