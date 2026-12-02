using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Unit : MonoBehaviour
{
    [SerializeField] private Transform _holdPoint;

    private float _moveSpeed;
    private Mover _mover;
    private Rigidbody _rigidbody;
    private Resource _carriedResource;
    private Vector3 _targetToMove;
    private Vector3 _baseCoordinates;

    public bool IsWorked { get; private set; }

    private void Awake()
    {
        _mover = new Mover();
        _rigidbody = GetComponent<Rigidbody>();

        _targetToMove = transform.position;
    }

    private void Update()
    {
        if (_targetToMove == transform.position)
        {
            _rigidbody.linearVelocity = Vector3.zero;
            return;
        }

        _mover.Move(_targetToMove, _moveSpeed, _rigidbody);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (_carriedResource != null)
        {
            return;
        }

        if (other.gameObject.TryGetComponent<Resource>(out Resource resource) && resource.IsCarried == false)
        {
            _carriedResource = resource;
            resource.Take(_holdPoint);
            _targetToMove = _baseCoordinates;
        }
    }

    public void Init(Vector3 baseCoordinates, float moveSpeed)
    {
        _baseCoordinates = baseCoordinates;
        _moveSpeed = moveSpeed;
    }

    public void SetTarget(Vector3 target) =>
        _targetToMove = target;

    public void StartWork() =>
        IsWorked = true;

    public void FinishWork() =>
        IsWorked = false;

    public bool HasResource()
    {
        return GetComponentInChildren<Resource>();
    }

    public void Drop()
    {
        if (_carriedResource == null)
        {
            return;
        }

        _carriedResource.Release();
        _carriedResource = null;

        _targetToMove = transform.position;
        FinishWork();
    }
}