using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class Meteor : MonoBehaviour
{
    private CinemachineImpulseSource cinemachineImpulseSource;
    [SerializeField]
    private float speed = 2f;

    // Start is called before the first frame update
    void Start()
    {
        cinemachineImpulseSource = GetComponent<CinemachineImpulseSource>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.down * Time.deltaTime * speed);

        if (transform.position.y < -11f)
        {
            Destroy(this.gameObject);
        }
    }



}
