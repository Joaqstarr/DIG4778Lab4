using UnityEngine;

public class MaintainDistanceFromTarget : MonoBehaviour
{
    [SerializeField]
    private Transform _target;

    private Rigidbody2D _rb;

    private float _targetDistance;

    [SerializeField]
    private float Kp = 10f;
    [SerializeField]
    private float Ki = 0.1f;
    [SerializeField]
    private float Kd = 5f;

    private float _integralSum;
    private float _previousError;

    private void Start()
    {
        if (_target == null)
            _target = GameObject.FindWithTag("Player").transform;

        _rb = GetComponent<Rigidbody2D>();
        _targetDistance = 4;


    }

    private void FixedUpdate()
    {
        if (!transform) return;

        float currentDistance = Vector3.Distance(transform.position, _target.position);
        float error = currentDistance - _targetDistance;

        float pTerm = Kp * error;

        _integralSum += error * Time.fixedDeltaTime;
        float iterm = Ki * _integralSum;

        float derivative = (error - _previousError) / Time.fixedDeltaTime;
        float dTerm = Kd * derivative;

        float totalForce = pTerm + iterm + dTerm;


        _rb.AddForce((_target.position - transform.position).normalized * totalForce);

        _previousError = error;
    }
}
