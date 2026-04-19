using System.Runtime.CompilerServices;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Person : Powered // INHERITANCE
{
    private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // INHERITANCE
    protected override void Stopped()
    {
        base.Stopped();
        animator.SetFloat("Speed_f", 0);
    }

    private void StartWalk(bool fwd)
    {
        movingTime = 3f;
        forwards = fwd;
        animator.SetFloat("Speed_f", 0.5f);
    }

    // POLYMORPHISM
    public override void MoveForward()
    {
        base.MoveForward();
        StartWalk(true);
    }

    public override void MoveBackward()
    {
        base.MoveBackward();
        StartWalk(false);
    }
}
