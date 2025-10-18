using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.AI;

interface IEatingObject{
    
    void Connect(GameObject go, GameObject thisG);
}
class EatingObject : IEatingObject
{
    int v = 0; 
    public List<GameObject> _gameObjects = new List<GameObject>();
    private int z;
    public EatingObject(Rigidbody2D[] gO){
        for(int i=0; i<gO.Length; i++) {
            _gameObjects.Add(gO[i].gameObject);
        
        }
    }

    public void Connect(GameObject obj, GameObject thisG){
        z++;
       
        foreach(GameObject zeta in _gameObjects) {
            if(zeta.GetComponent<PartOfEatObject>())
            {
                if(zeta.activeSelf && zeta.GetComponent<PartOfEatObject>().GetCooked()) v++;
            }
        }
        
        if(z>_gameObjects.Count-v){
            foreach(var gO in _gameObjects){
                if(gO.gameObject!=thisG) gO.SetActive(!gO.activeInHierarchy);
            }     
        }   
    
    }
}
public class EatObject : MonoBehaviour
{
    private EatingObject eatingObject;
    private List<GameObject> gameObjects = new List<GameObject>();
    private void Awake(){
        eatingObject = new EatingObject(this.gameObject.GetComponentsInChildren<Rigidbody2D>(includeInactive: true));
    }
    public void OnTriggerEnter2D(Collider2D other){
        if(other.gameObject.tag == "EatingObject"){
            eatingObject.Connect(other.gameObject, this.gameObject);
            SceneObject obj = other.GetComponent<SceneObject>();
            if(!obj.GetAnchor()) Destroy(obj);
        }
    }
    public void OnTriggerStay2D(Collider2D other)
    {
         if(other.gameObject.tag == "EatingObject"){
            SceneObject obj = other.GetComponent<SceneObject>();
            PartOfEatObject eobj = other.GetComponent<PartOfEatObject>();
            if(obj && !obj.GetAnchor() && eobj.GetCooked()) {
                    Destroy(obj);
            }
            
        }
    }
}
