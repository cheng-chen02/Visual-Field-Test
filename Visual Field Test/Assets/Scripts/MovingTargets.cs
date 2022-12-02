using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class MovingTargets : MonoBehaviour
{
    //GameObject go = GameObject.Find("FixationPoint");
   //FixationTarget other = (FixationTarget) go.GetComponent(typeof(FixationTarget));
    public GameObject other;
    public GameObject[] balloonPrefabs;  
    private Vector3 screenCenter; 
    public bool pop;
    public Image oldImage;
    public Sprite newImage;
    


    //private float startDelay = 2.0f; 
    //private float spawnInterval = 1.5f; 
    public int flag = 0;
    public int spaceCheck;
    
   
    // Start is called before the first frame update
    void Start()
    {
        screenCenter = new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0); 
        
        //InvokeRepeating("RandomBalloon", startDelay, spawnInterval); 
    }
    public void Update()
    {
        //pop=other.GetComponent<FixationTarget>().getPopped();
        //pop=other.getPopped();
        
        
        // if (flag == 0 ){
        //     
        // }
        if (Input.GetKeyDown(KeyCode.Space)){

            spaceCheck+=1; 
            flag = 1;
            if (spaceCheck==2){
                oldImage.sprite=newImage;
                flag=0;

            }
           
         }
         if (flag==1){
            
            transform.position = Vector3.Lerp(transform.position, screenCenter, 0.003f);
         }
         
        
        
            
        
        
        // if (flag == 0){
        // transform.position = Vector3.Lerp(transform.position, screenCenter, 0.003f); 
        // if (Input.GetKeyDown(KeyCode.Space)){ 
        //     flag = 1;
        // }
        // }

        // if () { 
        //     Destroy(gameObject); 
        // } 


    }  

   
     void RandomBalloon() { 

        int balloonIndex = Random.Range(0, balloonPrefabs.Length); 
        Instantiate(balloonPrefabs[balloonIndex], screenCenter, balloonPrefabs[balloonIndex].transform.rotation); 

    }

}


