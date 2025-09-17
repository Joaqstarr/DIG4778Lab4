using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Cinemachine;
using UnityEngine;

namespace Assets.Scripts
{
    internal class BigMeteorZoom : MonoBehaviour
    {
        private CinemachineCamera cinemachineCamera;

        private void Awake()
        {
            cinemachineCamera = GetComponent<CinemachineCamera>();
        }

        private void Update()
        {
            cinemachineCamera.Priority = BigMeteor.BigMeteorCount > 0 ? 11 : -1;
        }
    }
}
