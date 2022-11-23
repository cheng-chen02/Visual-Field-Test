using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingTargets : MonoBehaviour
{
    // Start is called before the first frame update
    private Rigidbody2D rb;
    private void Awake(){
        rb= GetComponent<Rigidbody2D>();
    }
    private void FixedUpdate(){
        rb.velocity= new Vector2(30f,-30f);
    }
}
