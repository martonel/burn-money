using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtTarget2D : MonoBehaviour
{
    public GameObject playerObj; // A követendõ objektum

    void Update()
    {
        if (playerObj != null)
        {
            Vector3 direction = playerObj.transform.position - transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle+120);
        }
    }
}
