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


    void OnMouseDown()
    {
        Move = false;
        gameObject.GetComponent<SpriteRenderer>().sprite = newFixPoint;
        
    }

}


