using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Unit : MonoBehaviour
{
    [SerializeField] private Transform _holdPoint;
    [SerializeField] private Mover _mover;

    private Rigidbody _rigidbody;
    private Resource _carriedResource;
    private Vector3 _targetToMove;
    private Vector3 _baseCoordinates;

    public bool IsWorked { get; private set; }

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();

        _mover.Init(_rigidbody);

        _targetToMove = transform.position;
    }

    private void Update()
    {
        if (_targetToMove == transform.position)
        {
            _rigidbody.linearVelocity = Vector3.zero;
            return;
        }

        _mover.Move(_targetToMove);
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

    public void Init(Vector3 baseCoordinates)
    {
        _baseCoordinates = baseCoordinates;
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

    public Resource Drop()
    {
        if (_carriedResource == null)
        {
            return null;
        }

        Resource resource = _carriedResource;

        resource.Release();
        _carriedResource = null;
        _targetToMove = transform.position;
        FinishWork();

        return resource;
    }
}