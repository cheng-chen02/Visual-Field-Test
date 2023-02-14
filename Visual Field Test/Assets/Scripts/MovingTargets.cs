using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class MovingTargets : MonoBehaviour
{
    private Vector3 m_pos;
    public Sprite newFixPoint;
    public bool Move = true;
    public float speed = 0.003f;

    // Initialising the initial positions of all the balloons
    Vector3 posB1 = new Vector3(-110,55,0);
    Vector3 posB2 = new Vector3(110,55,10);
    Vector3 posB3 = new Vector3(0,55,10);
    Vector3 posB4 = new Vector3(-110,-55,10);
    Vector3 posB5 = new Vector3(-110,-55,10);
    Vector3 posB6 = new Vector3(0,-55,10);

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
        
        if (Move == true){
            transform.position = Vector3.Lerp(transform.position, fixpointpos, speed);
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
        }
    }

    void spawnBalloons()
    {
        GameObject balloon1 = new GameObject();
        GameObject balloon2 = new GameObject();
        GameObject balloon3 = new GameObject();
        GameObject balloon4 = new GameObject();
        GameObject balloon5 = new GameObject();
        GameObject balloon6 = new GameObject();
        //private Sprite img;
        //balloon1.AddComponent(typeof(Image));
        //img = Resources.Load<Sprite>("Assets/Resources/balloon photo");
        //balloon1.GetComponent<Image>().sprite = img;
        /*GameObject[] spawnballoons;
        for(int i = 0; i < 6; i++)
        {
            spawnballoons[i] = new GameObject();
            spawnballoons[i].tag == "Balloon";
        }*/
        balloon1.transform.position = new Vector3(0,11,10);
        balloon2.transform.position = new Vector3(11,11,10);
        balloon3.transform.position = new Vector3(11,-11,10);
        balloon4.transform.position = new Vector3(0,12,10);
        balloon5.transform.position = new Vector3(-11,-11,10);
        balloon6.transform.position = new Vector3(-11,11,10);
        
    }

    // This method will return the distance of the clicked balloon relative to centre
    void distance() {
 
        Ray ray = Camera.main.ScreenPointToRay (Input.mousePosition);
        Plane plane = new Plane (Vector3.forward, transform.position);
        float dist = 0;
 
        if (plane.Raycast(ray, out dist)) {
            Vector3 pos = ray.GetPoint(dist);
            Debug.Log (pos);
            float distance = Vector2.Distance (this.transform.position, pos);
            Debug.Log (distance);
        }
    }

}


