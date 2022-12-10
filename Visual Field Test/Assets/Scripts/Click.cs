using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.UI;
public class Click : MonoBehaviour
{
    public Sprite newFixPoint;


    void OnMouseDown()
    {
        gameObject.GetComponent<SpriteRenderer>().sprite = newFixPoint;
        
    }
}