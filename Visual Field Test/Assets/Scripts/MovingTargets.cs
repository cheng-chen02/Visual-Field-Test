using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class MovingTargets : MonoBehaviour
{
    private Vector3 m_pos;
    public Sprite newFixPoint;
    public bool Move = true;

    // Start is called before the first frame update
    void Start()
    {
        Vector3 m_center = new Vector3(Screen.width / 2f, Screen.height / 2f, Camera.main.nearClipPlane);

        m_pos = Camera.main.ScreenToWorldPoint(m_center);
        m_pos.z = 0f;

    }

    private void Update()
    {
        if (Move == true){
            transform.position = Vector3.Lerp(transform.position, m_pos, 0.003f);
        }
    }

    //this method will delete all other balloons and spawn image on the balloon you clicked
    void OnMouseDown()
    {   //create an array to hold the balloon objects
        GameObject[] balloons;
        balloons = GameObject.FindGameObjectsWithTag("Balloon");
        Move = false;
        distance();
        gameObject.tag = "Clicked";
        foreach(GameObject b in balloons)
        {
            if(!(b.tag == "Clicked"))
            Destroy(b);
        }
        gameObject.GetComponent<SpriteRenderer>().sprite = newFixPoint;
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


