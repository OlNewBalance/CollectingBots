using System;
using UnityEngine;

[Serializable]
public class Mover
{
    private const float STOP_DISTANCE = 0.1f;

    public void Move(Vector3 target, float speed, Rigidbody rigidbody)
    {
        Vector3 direction = target - rigidbody.position;
        direction.y = 0f;

        if (direction.magnitude <= STOP_DISTANCE)
        {
            return;
        }

        Vector3 velocity = direction.normalized * speed;
        velocity.y = rigidbody.linearVelocity.y;
        rigidbody.linearVelocity = velocity;
        rigidbody.constraints = RigidbodyConstraints.FreezeRotationY;
    }
}