using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoalArrow : MonoBehaviour
{
    public Transform player;
    public Transform goal;

    void Update()
    {
        if (player == null || goal == null) return;

        Vector3 dir = goal.position - player.position;
dir.y = 0;

transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
transform.Rotate(0, -90f, 0); 
    }
}