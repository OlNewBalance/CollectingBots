using UnityEngine;

public class Resource : MonoBehaviour
{
    private enum State { Inactive, Free, Reserved, Carried }

    [SerializeField] private Collider _collider;

    private State _state;

    public bool IsCarried => _state == State.Carried;

    public bool IsInactive => _state == State.Inactive;

    public void Awake()
    {
        _state = State.Inactive;
        gameObject.SetActive(false);
    }

    //private void OnCollisionEnter(Collision other)
    //{
    //    if (other.gameObject.TryGetComponent<Base>(out _))
    //    {
    //        gameObject.SetActive(false);
    //    }
    //}

    public void Spawn(Vector3 position)
    {
        transform.position = new Vector3(position.x, 0, position.z);
        gameObject.SetActive(true);
        _state = State.Free;
    }

    public bool TryReserve()
    {
        if (_state != State.Free)
            return false;

        _state = State.Reserved;
        return true;
    }

    public void Take(Transform holdPoint)
    {
        _state = State.Carried;
        _collider.enabled = false;

        transform.SetParent(holdPoint);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public void Release()
    {
        _state = State.Inactive;
        transform.SetParent(null);
        _collider.enabled = true;
        gameObject.SetActive(false);
    }
}