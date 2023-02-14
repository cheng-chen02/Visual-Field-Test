using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class MovingTargets : MonoBehaviour
{
    private Vector3 m_pos;
    public Sprite newFixPoint;
    public bool Move = true;
    public float timer = 0;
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
        `
        Vector3 fixpointpos = fixpoint.transform.position;
        
        if (Move == true){
<<<<<<< HEAD
            

            transform.position = Vector3.Lerp(transform.position, m_pos, timer/5000);
            timer+=Time.deltaTime;
>>>>>>> cdf91d2e1a9e2e9f299243d4614b796beb944b12
        }
    }

    //this method will delete all other balloons and spawn image on the balloon you clicked
    void OnMouseDown()
    {   //create an array to hold the balloon objects
        GameObject[] balloons;
        //create an array of fixation point objects
        GameObject[] fix;
        //load the array with the tagged objects(Balloon) and (Fixation Point)
        balloons = GameObject.FindGameObjectsWithTag("Balloon");
        fix = GameObject.FindGameObjectsWithTag("Fixation Point");
        //set move to false to stop object from moving to center
        Move = false;
        //get the distance when clicked, returns the clicked balloons distance in console
        distance();
        //delete previous fixation point
        foreach(GameObject f in fix)
        {   //if tag is clicked, dont destroy
            if((f.tag == "Fixation Point"))
            Destroy(f);
        }
        //change the clicked objects tag so it doesnt get destroyed
        gameObject.tag = "Fixation Point";
        //destroy all objects with balloon tag
        foreach(GameObject b in balloons)
        {   //if tag is clicked, dont destroy
            if(!(b.tag == "Fixation Point"))
            Destroy(b);
        }
        //spawn the garfield
        gameObject.GetComponent<SpriteRenderer>().sprite = newFixPoint;
        spawnBalloons();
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


