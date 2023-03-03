using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text;
using System.IO;

public class ContourGraph : MonoBehaviour
{
    Vector3[] Clicked=new Vector3[6];

    // Start is called before the first frame update
    void Start()
    {
     readCSV();
    ContourDrawing();   
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void readCSV() { 
        
         //Loading the dataset from Unity's Resources folder 
         
        //Splitting the dataset in the end of line 
        string[] dataLines = File.ReadAllLines(getPath());
        //Iterating through the split dataset in order to spli into rows 
        
        for(int q = 0; q < 6;q++){
            Debug.Log(q+dataLines[q]);
            
            Debug.Log("Reading");
            
            if (dataLines[q].StartsWith ("(") && dataLines[q].EndsWith (")")) {
             dataLines[q] = dataLines[q].Substring(1, dataLines[q].Length-2);
         }
         string[] sArray = dataLines[q].Split(',');
          Vector3 result = new Vector3(
             float.Parse(sArray[0]),
             float.Parse(sArray[1]),
             float.Parse(sArray[2]));
                Clicked[q]=result;
        
        }
            // for(int d = 0; d < Clicked.Count; d++) {
            //     Debug.Log(Clicked[d]); // this shows split sequential data that is column-first, then row 
            // }
    

    } 

     
    void ContourDrawing(){
        GameObject[] dots = (GameObject[]) UnityEngine.Object.FindObjectsOfType(typeof(GameObject));
        Debug.Log("AAAAAAAA");
        foreach(GameObject i in dots){
            //Debug.Log(i.tag);
            Debug.Log("MAYBE");
            if(i.tag=="c1"){
                Debug.Log(Clicked[0]);
                i.transform.position=Clicked[0];
            } else if(i.tag=="c2"){
                i.transform.position=Clicked[1];
            }else if(i.tag=="c3"){
                i.transform.position=Clicked[2];
            }else if(i.tag=="c4"){
                i.transform.position=Clicked[3];
            }else if(i.tag=="c5"){
                i.transform.position=Clicked[4];
            }else if(i.tag=="c6"){
                i.transform.position=Clicked[5];
            }
        }
    }
        
    //     }
    // public static Vector3 StringToVector3(string sVector)
    //  {
    //      // Remove the parentheses
    //      if (sVector.StartsWith ("(") && sVector.EndsWith (")")) {
    //          sVector = sVector.Substring(1, sVector.Length-2);
    //      }
 
    //      // split the items
    //      string[] sArray = sVector.Split(',');
    //     Debug.Log(sArray[0]);
    //     Debug.Log(sArray[1]);
    //     Debug.Log(sArray[2]);
    //      // store as a Vector3
    //      Vector3 result = new Vector3(
    //          float.Parse(sArray[0]),
    //          float.Parse(sArray[1]),
    //          float.Parse(sArray[2]));
 
    //      return result;
    //  }
     string getPath() 
    { 

        return Application.dataPath + "/Resources/results.csv"; 

    } 
}
