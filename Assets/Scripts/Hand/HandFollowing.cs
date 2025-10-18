using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandFollowing : MonoBehaviour
{
    [SerializeField] private Transform point; 
    [SerializeField] private Transform hand;
    private float distance;
    [SerializeField] private float time;

    private void Start(){
        distance = Vector2.Distance(hand.position, point.position);
    }
    private void FixedUpdate()
    {   
        Follow();
        Look();   
    }
    private void Look(){
        Vector2 direction = point.position - hand.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        hand.rotation = Quaternion.Euler(0, 0, Mathf.Clamp(angle, 40, 140));
    }
    private void Follow(){
        //hand.transform.position.  Vector2(point.position.x, point.position.y-distance);
        hand.position = Vector2.Lerp(hand.transform.position,  new Vector2(point.position.x, point.position.y-distance), time);
    }
    
}
