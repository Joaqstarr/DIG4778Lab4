using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Cinemachine;
using UnityEngine;

namespace Assets.Scripts
{
    internal class Health : MonoBehaviour
    {
        CinemachineImpulseSource cinemachineImpulseSource;
        private int hitCount;
        [SerializeField]
        private int health = 1;

        private void Awake()
        {
            cinemachineImpulseSource = GetComponent<CinemachineImpulseSource>();
        }
        private void OnTriggerEnter2D(Collider2D whatIHit)
        {
            if (whatIHit.tag == "Player")
            {
                GameObject.Find("GameManager").GetComponent<GameManager>().gameOver = true;
                Destroy(whatIHit.gameObject);
                Destroy(this.gameObject);
                cinemachineImpulseSource.GenerateImpulse();
            }
            else if (whatIHit.tag == "Laser")
            {
                hitCount++;
                GameObject.Find("GameManager").GetComponent<GameManager>().meteorCount++;
                Destroy(whatIHit.gameObject);

                if (hitCount >= health)
                {
                    cinemachineImpulseSource.GenerateImpulse();
                    Destroy(this.gameObject);
                }
            }
        }

    }
}
