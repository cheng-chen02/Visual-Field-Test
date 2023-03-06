using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO; 
using System; 
using System.Text; 

public class MovingTargets : MonoBehaviour
{
    private Vector3 m_pos;
    public Sprite newFixPoint;
    public bool Move = true;

    public float timer = 0;
    public float unitysize;
    public float unityx = 200;
    public float unityy = 100;
    //counter for amount of balloons popped
    public int popCounter = 0;
    


    // Start is called before the first frame update
    void Start()
    {
        Vector3 m_center = new Vector3(Screen.width / 2f, Screen.height / 2f, Camera.main.nearClipPlane);

        m_pos = Camera.main.ScreenToWorldPoint(m_center);
        m_pos.z = 0f;
    }

    private void FixedUpdate()
    {   //only move if balloon is not clicked
        //balloons move towards fixation point
        GameObject fixpoint = GameObject.FindGameObjectWithTag("Fixation Point");
        Vector3 fixpointpos = fixpoint.transform.position;
        
        if (Move == true) {
            float s = 0.002f;
            transform.position = Vector3.Lerp(transform.position, fixpointpos, s);
        }
    }

    // This method will delete a clicked balloon, and turn it into a new fixation point. It also moves
    // all the other balloons back to their initial position

    void OnMouseDown()
    {   // Create an array to hold all of the objects that currentl exist
        GameObject[] obs = (GameObject[]) UnityEngine.Object.FindObjectsOfType(typeof(GameObject));
        
        Move = false; // Set move to false to stop object from moving to center
        distance(); // Get the distance when clicked, returns the clicked balloons distance in console

        // Make sure if user clicks fixation point, it does not get destroyed
        if(gameObject.tag == "Fixation Point")
            return;

        // Delete the previous fixation point
        foreach(GameObject ob in obs)
        {
            if(ob.tag == "Fixation Point")
                Destroy(ob);
        }
        gameObject.tag = "Fixation Point"; // Change the clicked balloon's tag, so it becomes the new fixation point
        gameObject.GetComponent<SpriteRenderer>().sprite = newFixPoint; // Change the clicked balloon's sprite to the fixation point sprite
        gameObject.GetComponent<SpriteRenderer>().color = new Color(1.0f,1.0f,1.0f,1.0f); // Make sure opacity of fixation point is full
        gameObject.transform.localScale = new Vector3(0.05f,0.1f,1.0f); // Make sure scale of fixation point stays the same

        // Move all the balloons back to their initial positions
        resetPositionsC1(obs); 
        resetPositionsC2(obs);
        resetPositionsC3(obs);
    }

    // Move all the balloons back to their initial position, based on the contour, C1 means contour 1
    void resetPositionsC1(GameObject[] obs) {
        // Initialising the initial positions of all the balloons
        Vector3 posB1 = new Vector3(-110,55,0);
        Vector3 posB2 = new Vector3(0,55,10);
        Vector3 posB3 = new Vector3(110,55,10);
        Vector3 posB4 = new Vector3(110,-55,10);
        Vector3 posB5 = new Vector3(0,-55,10);
        Vector3 posB6 = new Vector3(-110,-55,10);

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
            popCounter++;
        }
    }

    // Move all the balloons back to their initial position, based on the contour, C2 means contour 2
    void resetPositionsC2(GameObject[] obs) {
        // Initialising the initial positions of all the balloons
        Vector3 posB1 = new Vector3(-130,75,10);
        Vector3 posB2 = new Vector3(0,75,10);
        Vector3 posB3 = new Vector3(130,75,10);
        Vector3 posB4 = new Vector3(130,-75,10);
        Vector3 posB5 = new Vector3(0,-75,10);
        Vector3 posB6 = new Vector3(-130,-75,10);

        foreach(GameObject ob in obs)
        {
            if(ob.tag == "b21")
                ob.transform.position = posB1;
            else if(ob.tag == "b22")
                ob.transform.position = posB2;
            else if(ob.tag == "b23")
                ob.transform.position = posB3;
            else if(ob.tag == "b24")
                ob.transform.position = posB4;
            else if(ob.tag == "b25")
                ob.transform.position = posB5;
            else if(ob.tag == "b26")
                ob.transform.position = posB6;
                //increase counter here
            popCounter++;
        }
    }

    // Move all the balloons back to their initial position, based on the contour, C2 means contour 2
    void resetPositionsC3(GameObject[] obs) {
        // Initialising the initial positions of all the balloons
        Vector3 posB1 = new Vector3(-150,95,10);
        Vector3 posB2 = new Vector3(0,95,10);
        Vector3 posB3 = new Vector3(150,95,10);
        Vector3 posB4 = new Vector3(150,-95,10);
        Vector3 posB5 = new Vector3(0,-95,10);
        Vector3 posB6 = new Vector3(-150,-95,10);

        foreach(GameObject ob in obs)
        {
            if(ob.tag == "b31")
                ob.transform.position = posB1;
            else if(ob.tag == "b32")
                ob.transform.position = posB2;
            else if(ob.tag == "b33")
                ob.transform.position = posB3;
            else if(ob.tag == "b34")
                ob.transform.position = posB4;
            else if(ob.tag == "b35")
                ob.transform.position = posB5;
            else if(ob.tag == "b36")
                ob.transform.position = posB6;
                //increase counter here
            popCounter++;
        }
    }

    void calcUnitySize()
    {
        unitysize = Mathf.Sqrt((unityx * unityx) + (unityy * unityy));
    }
    // This method will return the distance of the clicked balloon relative to centre
    void distance() {
 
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
            writeCSV(x, y); //Write to a csv file 
            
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
    
     void readCSV() { 

         //Loading the dataset from Unity's Resources folder 
        var dataset = Resources.Load<TextAsset>("results"); 
        //Splitting the dataset in the end of line 
        var dataLines = dataset.text.Split('\n'); 
        //Iterating through the split dataset in order to spli into rows 
        for(int i = 0; i < dataLines.Length; i++) {
            var data = dataLines[i].Split(',');
            for(int d = 0; d < data.Length; d++) {
                Debug.Log(data[d]); // this shows split sequential data that is column-first, then row 
            }
        }

    } 

    string getPath() 
    { 
        return Application.dataPath + "/results.csv"; 
    } 

    void writeCSV(float x, float y) { 

        string filePath = getPath();
        Debug.Log(getPath()); 
 
        StreamWriter writer = new StreamWriter(filePath, true); 

        // for (int i = 0; i < xValues.Count; i++)
        // {
 
            writer.Write(Convert.ToString(x));
 
        // } 

        // for (int j = 0; j < yValues.Count; j++)
        // {
 
            writer.Write("," + Convert.ToString(y) + "\n"); 
        // } 

        writer.Close(); 

    } 

}