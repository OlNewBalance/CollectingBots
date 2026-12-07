using System;
using UnityEngine;

[Serializable]
public class Mover
{
    private const float STOP_DISTANCE = 0.1f;

    [SerializeField] private float _moveSpeed;

    private Rigidbody _rigidbody;

    public void Init(Rigidbody rigidbody)
    {
        _rigidbody = rigidbody;
        _rigidbody.constraints = RigidbodyConstraints.FreezeRotation;
    }

    public void Move(Vector3 target)
    {
        Vector3 direction = target - _rigidbody.position;
        direction.y = 0f;

        if (direction.magnitude <= STOP_DISTANCE)
        {
            return;
        }

        Vector3 velocity = direction.normalized * _moveSpeed;
        velocity.y = _rigidbody.linearVelocity.y;
        _rigidbody.linearVelocity = velocity;
    }
}