using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.UIElements;

public class CutMiniGame : MonoBehaviour
{
    [SerializeField] private HandInteraction handInteraction;
    [SerializeField] private GameObject _sprite;
    [SerializeField] private GameObject panel;
    private LineRenderer Lr;
    private bool miniGame = false;
    private Vector3 firstP;
    private Vector3 nextP;

    private void Start(){
        Lr = GetComponent<LineRenderer>();
    }
    private void OnStartGame(GameObject sprite){
        handInteraction.Disable();
        panel.SetActive(true); _sprite.SetActive(true);
        sprite.GetComponent<SceneObject>().SetAnchor(false);
        SetSprite(sprite.GetComponent<SpriteRenderer>().sprite);
        miniGame = true;
    }
    private void Update(){
        if(miniGame && Input.GetMouseButton(0)){
                if(Input.GetMouseButtonDown(0)) firstP = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                if (firstP!=null) nextP = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Lr.SetPositions(new Vector3[2]{TransformVector3(firstP),TransformVector3(nextP)});
        }
        else if(miniGame && !Input.GetMouseButton(0)){
            Lr.SetPositions(new Vector3[2]{Vector3.zero,Vector3.zero});
            if(nextP != Vector3.zero && firstP!= Vector3.zero){
                print(CheckLineRenderIntersection());
                firstP = Vector2.zero;
                nextP = Vector2.zero;  
            }
        }
        
    }
    private Vector2 CheckLineRenderIntersection(){
        //print(Vector2.Distance(firstP, nextP));
        for(int i=0; i<Vector3.Distance(firstP, nextP)*0.15f; i++)
        {
            Vector2 step = (nextP-firstP)*0.15f;
            Vector2 pos = firstP;
            pos += step;
            print(pos);
            if(Vector2.Distance(_sprite.transform.position, pos) < 1.5f){
                return pos;
            }
        }
        return Vector2.zero;
    }
    private void SetSprite(Sprite spr){
        _sprite.GetComponent<SpriteRenderer>().sprite = spr;
        _sprite.transform.localScale = new Vector3(10,10,0);
    }

    public void OnTriggerStay2D(Collider2D other){
        if(other.gameObject.tag == "EatingObject"){
            SceneObject obj = other.GetComponent<SceneObject>();
            if(!obj.GetAnchor()) OnStartGame(other.gameObject);
        }
    }
    private Vector3 TransformVector3(Vector3 vector){
        return new Vector3(vector.x,vector.y, -4);
    }
}
