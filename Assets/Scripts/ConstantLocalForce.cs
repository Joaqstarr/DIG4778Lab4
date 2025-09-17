using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ConstantLocalForce : MonoBehaviour
{
    private Rigidbody2D _rb;

    [SerializeField]
    private Vector3 _force = Vector3.right;
    [SerializeField]
    private float _forceMagnitude = 10f;
    [SerializeField]
    private float _distanceEffect = 0.2f;
    private Transform _target;
    void Start()
    {
        if (_target == null)
            _target = GameObject.FindWithTag("Player").transform;

        _rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        float distanceToTarget = Vector3.Distance(transform.position, _target.position);

        Vector3 worldForce = transform.TransformDirection(_force.normalized);

        _rb.linearVelocity = worldForce;
        _rb.AddRelativeForce(_force.normalized * _forceMagnitude * distanceToTarget * _distanceEffect, ForceMode2D.Force);
    }
}
