using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenWrap : MonoBehaviour
{
    void Update()
    {
        Vector3 newPosition = transform.position;
        Vector3 screenBounds = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));

        // Ha bal oldalon kimegy, akkor a jobb oldalra kerül
        if (newPosition.x < -screenBounds.x)
        {
            newPosition.x = screenBounds.x;
        }
        // Ha jobb oldalon kimegy, akkor a bal oldalra kerül
        else if (newPosition.x > screenBounds.x)
        {
            newPosition.x = -screenBounds.x;
        }

        // Ha alul kimegy, akkor a felsõ oldalra kerül
        if (newPosition.y < -screenBounds.y)
        {
            newPosition.y = screenBounds.y;
        }
        // Ha felül kimegy, akkor az alsó oldalra kerül
        else if (newPosition.y > screenBounds.y)
        {
            newPosition.y = -screenBounds.y;
        }

        transform.position = newPosition;
    }
}
