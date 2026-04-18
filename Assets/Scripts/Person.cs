using System.Runtime.CompilerServices;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Person : Entity // INHERITANCE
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

    // ABSTRACTION
    protected void ProcessWalk()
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
                StopWalk();
            }
        }

    }

    protected void StopWalk()
    {
        movingTime = 0f;
        animator.SetFloat("Speed_f", 0);
    }

    protected void StartWalk(bool fwd)
    {
        movingTime = 3f;
        forwards = fwd;
        animator.SetFloat("Speed_f", 0.5f);
    }

    // POLYMORPHISM
    public override void MoveForward()
    {
        Debug.Log("Move fwd");
        StartWalk(true);
    }

    public override void MoveBackward()
    {
        Debug.Log("Move fwd");
        StartWalk(false);
    }
}
