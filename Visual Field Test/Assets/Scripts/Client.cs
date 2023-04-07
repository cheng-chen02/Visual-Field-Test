using System;

[Serializable]
public class Client
{
    public string clientName;
    public string clientDOB;
    public string clientEye;

    public Client() { }
    
    public Client(string name, string DOB, string eye)
    {
        clientName = name;
        clientDOB = DOB;
        clientEye = eye;
    }
    
}
