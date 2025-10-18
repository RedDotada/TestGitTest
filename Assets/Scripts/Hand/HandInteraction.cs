using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class HandInteraction : MonoBehaviour
{
    [SerializeField] private Transform hand;
    [SerializeField] private LayerMask lm;
    
    private Vector2 GetCursorPosition(){
        Vector3 mous3 = Input.mousePosition;
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(mous3);
        return mousePos;
    }
    private void Update(){
        if(Input.GetMouseButtonDown(0)) Interact();
        if(Input.GetMouseButtonUp(0)) Interact();
    }
    private void Interact(){
            Vector2 rayPos = GetCursorPosition();
            RaycastHit2D result = Physics2D.Raycast(rayPos, Vector3.forward, 50f, lm);
            if (result && result.rigidbody.gameObject.GetComponent<SceneObject>()) result.rigidbody.gameObject.GetComponent<SceneObject>().Interact();
    }
    public void Disable(){
        this.GetComponent<HandToCursor>().enabled = false;
        this.enabled = false;
    }
    public void Enable(){
        this.GetComponent<HandToCursor>().enabled = true;
        this.enabled = true;
    }
}





