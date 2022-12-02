using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FixationTarget : MonoBehaviour
{
    
    public Image oldImage;
    public Sprite newImage;
    //public MovingTargets other;
    public GameObject startFixation;
    public int spaceCheck;
   // private static FixationTarget instance; 
    //public bool popped=false;
    //public class MovingTargets : MonoBehaviour {Update();}
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    { 
        //startFixation.setActive(true);
       if (Input.GetKeyDown(KeyCode.Space)){ 
            spaceCheck+=1;
            oldImage.sprite=newImage;
           // instance.popped();
           if (spaceCheck==2){
                startFixation.SetActive(false);
           }
            
           // startFixation.setActive(false);
            //opped=true;
       
    } 
    }

    


    // private void popped(){
    //     instance=this;
    // }

    
} 