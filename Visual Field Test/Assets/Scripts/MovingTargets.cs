using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingTargets : MonoBehaviour
{

    public GameObject[] balloonPrefabs; 
    private float balloonRangeX = 30.0f; 
    private float balloonPosY = -30.0f; 
    private float balloonDelay = 2.0f; 
    private float balloonInterval = 1.5f;  

    // Start is called before the first frame update
    private Rigidbody2D rb;
    private void Awake(){
        rb= GetComponent<Rigidbody2D>(); 
        //InvokeRepeating method will keep calling our LaunchBalloon method starting at 2 seconds every 1.5 seconds 
        InvokeRepeating("LaunchBalloon", balloonDelay, balloonInterval);   

    }
    private void FixedUpdate(){
        rb.velocity= new Vector2(30f,-30f); 
        // if (Input.GetKeyDown(KeyCode.Space)){
        //    Destroy(gameObject); 
        // }   
    } 

    //method that launches a random balloon 
    void LaunchBalloon() { 

        int balloonIndex = Random.Range(0, balloonPrefabs.Length); 
        Vector3 balloonPos = new Vector3(Random.Range(-balloonRangeX, balloonRangeX), 0, balloonPosY); 
            
        //Instantiate(balloonPrefabs[balloonIndex], balloonPos, balloonPrefabs[balloonIndex].transform.rotation); 
    
    } 

}
