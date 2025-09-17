using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BigMeteor : MonoBehaviour
{
    public static int BigMeteorCount = 0;

    private void OnEnable()
    {
        BigMeteorCount++;
    }

    private void OnDisable()
    {
        BigMeteorCount--;
    }
}
