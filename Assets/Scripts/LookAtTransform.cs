using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class LookAtTransform : MonoBehaviour
{
    private Rigidbody2D _rb;
    [SerializeField]
    private Transform _target;
    void Start()
    {
        if (_target == null)
            _target = GameObject.FindWithTag("Player").transform;
        _rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        Vector3 targForward = (_target.position - transform.position).normalized;

        Vector3 up = Vector3.forward;
        Vector3 right = Vector3.Cross(up, targForward).normalized;

        Matrix4x4 m = new Matrix4x4();
        m.SetColumn(0, new Vector4(right.x, right.y, right.z, 0));
        m.SetColumn(1, new Vector4(up.x, up.y, up.z, 0));
        m.SetColumn(2, new Vector4(targForward.x, targForward.y, targForward.z, 0));
        m.SetColumn(3, new Vector4(0, 0, 0, 1));

        _rb.MoveRotation(m.rotation);
    }

}
