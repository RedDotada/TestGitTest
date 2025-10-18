using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandToCursor : MonoBehaviour
{
    [SerializeField] private Transform point;

    private void Update(){
        GetCursorPosition();
    }
    private void GetCursorPosition(){
        Vector3 mous3 = Input.mousePosition;
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(mous3);
        point.position = mousePos;
    }
}
