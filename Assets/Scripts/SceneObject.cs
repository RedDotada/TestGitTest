using System.Collections;
using System.Collections.Generic;
using UnityEngine;

interface IMovableObject{
    void Move();
}
public class SObject : IMovableObject
{
    private GameObject obj;
    public bool Anchored = false;

    public SObject(GameObject gameObject){
        obj = gameObject;
    }

    public void Move(){
        Anchored = !Anchored;
    }
}
// zetka


public class SceneObject : MonoBehaviour
{
    // Cube
    SObject sObject;
    private void Start(){
        sObject = new SObject(this.gameObject);
    }
    private void Update()
    {
        if(sObject.Anchored){
            transform.position = cursorPos();
        }
    }
    private Vector2 cursorPos(){
        Vector3 mous3 = Input.mousePosition;
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(mous3);
        return mousePos;
    }
    public bool GetAnchor(){
        return sObject.Anchored;
    }
    public void SetAnchor(bool Anchor){
        sObject.Anchored = Anchor;
    }
    public void Interact(){
        sObject.Move();
    }
}
