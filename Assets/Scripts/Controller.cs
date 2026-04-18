using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class Controller : MonoBehaviour
{
    public List<Entity> objs;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    public void DoActionMoveForwards()
    {
        foreach (Entity ent in objs)
        {
            ent.MoveForward();
        }
    }

    public void DoActionMoveBack()
    {
        foreach (Entity ent in objs)
        {
            ent.MoveBackward();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
