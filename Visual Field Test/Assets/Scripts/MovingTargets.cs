using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingTargets : MonoBehaviour
{

    public GameObject[] balloonPrefabs;  
    private Vector3 screenCenter; 
    //private float startDelay = 2.0f; 
    //private float spawnInterval = 1.5f; 
    public int flag = 0;
    

    // Start is called before the first frame update
    void Start()
    {
        screenCenter = new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0); 
        //InvokeRepeating("RandomBalloon", startDelay, spawnInterval); 
    }
    private void Update()
    {

        if (flag == 0){
        transform.position = Vector3.Lerp(transform.position, screenCenter, 0.003f); 
        if (Input.GetKeyDown(KeyCode.Space)){ 
            flag = 1;
        }
        }

        // if () { 
        //     Destroy(gameObject); 
        // } 

    }  

     void RandomBalloon() { 

        int balloonIndex = Random.Range(0, balloonPrefabs.Length); 
        Instantiate(balloonPrefabs[balloonIndex], screenCenter, balloonPrefabs[balloonIndex].transform.rotation); 

    }

    private void OnTriggerEnter(Collider other) { 
        Destroy(gameObject); 
        Destroy(other.gameObject); 
    } 
}
