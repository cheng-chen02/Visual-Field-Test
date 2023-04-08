using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Client
{
    public string name;
    public string DOB;
    public string hospitalNum;
    public string eye;

    public Client(string name, string DOB, string hospitalNum, string eye)
    {
        this.name = name;
        this.DOB = DOB;
        this.hospitalNum = hospitalNum;
        this.eye = eye;
    }
}
