using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO; 
using System; 
using System.Text; 
using UnityEngine.SceneManagement;

public class MovingTargets : MonoBehaviour
{
    static int count;
    private Vector3 m_pos;
    public Sprite newFixPoint;
    public bool Move = true;

    public float timer = 0;
    public float unitysize;
    public float unityx = 200;
    public float unityy = 100;
    //counter for amount of balloons popped
    public int popCounter=0;
    // Initialising the initial positions of all the balloons
    Vector3 posB1 = new Vector3(-110,55,0);
    Vector3 posB2 = new Vector3(0,55,10);
    Vector3 posB3 = new Vector3(110,55,10);
    Vector3 posB4 = new Vector3(110,-55,10);
    Vector3 posB5 = new Vector3(0,-55,10);
    Vector3 posB6 = new Vector3(-110,-55,10);
    public static List<Vector3> Clicked = new List<Vector3>();

    // Start is called before the first frame update
    void Start()
    {
        
        Vector3 m_center = new Vector3(Screen.width / 2f, Screen.height / 2f, Camera.main.nearClipPlane);
        
        m_pos = Camera.main.ScreenToWorldPoint(m_center);
        m_pos.z = 0f;
        string filePath = getPath();
        Debug.Log(getPath()); 
 
        StreamWriter writer = new StreamWriter(filePath, false);
        writer.Write("");
        writer.Close();
    }
    private void Update(){

    }
    private void FixedUpdate()
    {   //only move if balloon is not clicked
        //balloons move towards fixation point
        GameObject fixpoint = GameObject.FindGameObjectWithTag("Fixation Point");
        
        Vector3 fixpointpos = fixpoint.transform.position;
        
        if (Move == true){
            float s = 0.002f;
            transform.position = Vector3.Lerp(transform.position, fixpointpos, s);

        }
    }

    // This method will delete a clicked balloon, and turn it into a new fixation point. It also moves
    // all the other balloons back to their initial position

    int OnMouseDown()
    {   // Create an array to hold all of the objects that currentl exist
        GameObject[] obs = (GameObject[]) UnityEngine.Object.FindObjectsOfType(typeof(GameObject));
        Ray ray = Camera.main.ScreenPointToRay (Input.mousePosition);
        Vector3 pos = ray.GetPoint(0);
        Move = false; // Set move to false to stop object from moving to center
        Clicked.Add(pos);  // Get the distance when clicked, returns the clicked balloons distance in console
        distance(gameObject.tag);
       

        // Make sure if user clicks fixation point, it does not get destroyed
        if(gameObject.tag == "Fixation Point")
            return 0;

        // Delete the previous fixation point
        foreach(GameObject ob in obs)
        {
            if(ob.tag == "Fixation Point")
                Destroy(ob);
                
        }

        gameObject.tag = "Fixation Point"; // Change the clicked balloon's tag, so it becomes the new fixation point
        gameObject.GetComponent<SpriteRenderer>().sprite = newFixPoint; // Change the clicked balloon's sprite to the fixation point sprite

        // Move the balloons back to their initial positions
        foreach(GameObject ob in obs)
        {
            
            if(ob.tag == "b1")
                ob.transform.position = posB1;
            else if(ob.tag == "b2")
                ob.transform.position = posB2;
            else if(ob.tag == "b3")
                ob.transform.position = posB3;
            else if(ob.tag == "b4")
                ob.transform.position = posB4;
            else if(ob.tag == "b5")
                ob.transform.position = posB5;
            else if(ob.tag == "b6")
                ob.transform.position = posB6;
                //increase counter here
           

        }
         
        
        //if counter reaches 6, made a full contour switch scene
        if(Clicked.Count==6)
        {
            SceneManager.LoadScene("Contour");
            Debug.Log("YEs");
            
            
        }
        foreach(Vector3 poss in Clicked){
            Debug.Log(poss);
        }
        popCounter++;
        Debug.Log(popCounter);
        return popCounter;
    }
    void calcUnitySize()
    {
        unitysize = Mathf.Sqrt((unityx * unityx) + (unityy * unityy));
    }
    // This method will return the distance of the clicked balloon relative to centre
    void distance(string gameTag) {
 
        Ray ray = Camera.main.ScreenPointToRay (Input.mousePosition);
        Plane plane = new Plane (Vector3.forward, transform.position);
        float dist = 0;
        Vector3 mousePos=Input.mousePosition;
        GameObject fixpoint = GameObject.FindGameObjectWithTag("Fixation Point");
        
        Vector3 fixpointpos = fixpoint.transform.position;
        
        // float mousePosX=ray.transform.x- fixpointpos.x;
        // float mousePosY=ray.transform.y- fixpointpos.y;
        // Debug.Log(mousePosX);
        // Debug.Log(mousePosY);
        // Debug.Log(fixpointpos);
        // Debug.Log(mousePos);

        
        
        
        if (plane.Raycast(ray, out dist)) {
            Vector3 pos = ray.GetPoint(dist);
        //    / Debug.Log (pos);
            float x= pos.x-fixpointpos.x;
            float y=pos.y-fixpointpos.y;
            print("The x coordinate is :" +x);
            print("The y coordinate is :"+y); 
            print("The angle is" + angle(x,y));
            writeCSV(pos,gameTag); //Write to a csv file 
            count++;
            Debug.Log("This is the count returned: "+count);
            
            float distance = Vector2.Distance (fixpointpos, pos);
            print("The distance between the points is :" + distance);
        }
    } 
    float angle(float x, float y)
    {
        float angle = Mathf.Atan(y/x);
        angle = Mathf.Abs(angle * (180/Mathf.PI));
        return angle;
    }
    
    
        string getPath() 
    { 

        return Application.dataPath + "/Resources/results.csv"; 

    } 
      

    void writeCSV(Vector3 pos, string gameTag) { 

        string filePath = getPath();
        Debug.Log(getPath()); 
 
        StreamWriter writer = new StreamWriter(filePath, true); 

        // for (int i = 0; i < xValues.Count; i++)
        // {
 
            writer.Write(Convert.ToString(pos));
            writer.Write(",");
            if (gameTag=="b1"){
                writer.Write("0");
            } else if (gameTag=="b2"){
                writer.Write("1");
            }
            else if (gameTag=="b3"){
                writer.Write("2");
            }
            else if (gameTag=="b4"){
                writer.Write("3");
            }
            else if (gameTag=="b5"){
                writer.Write("4");
            }
            else if (gameTag=="b6"){
                writer.Write("5");
            }
            
            writer.Write("\n");
            
            Debug.Log("This is count: "+count);
            
        // } 

        // for (int j = 0; j < yValues.Count; j++)
        // {
 
          
        // } 

        writer.Close(); 
        
    } 
    
    
        
}


