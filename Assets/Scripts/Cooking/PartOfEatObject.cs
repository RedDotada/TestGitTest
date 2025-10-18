using System.Collections;
using System.Collections.Generic;
using UnityEngine;

enum part{
    nocooked = 0,
    sliced = 1,
    fried = 2,
    milled = 3,
    readyup = 4
}


public class PartOfEatObject : MonoBehaviour
{
    [SerializeField] private part tpart = 0;
    [SerializeField] private List<part> possibles = new List<part>();
    
    public bool GetCooked(){
        if(tpart==possibles[possibles.Count-1]) return true;
        else return false;
    }
    public void ChangeStatment(int state){
        tpart = (part)state;
    }     
}
