using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Firebase;
using Firebase.Database;

public class DataBridge : MonoBehaviour
{
    public TMP_InputField nameInput, DOBInput, eyeInput;

    private string userID;
    private DatabaseReference dbReference;


    void Start()
    {
        userID = SystemInfo.deviceUniqueIdentifier;
        dbReference = FirebaseDatabase.DefaultInstance.RootReference;
    }

    public void CreateUser()
    {
        Client newClient = new Client(nameInput.text, DOBInput.text, eyeInput.text);
        string json = JsonUtility.ToJson(newClient);

        dbReference.Child("clients").Child(userID).SetRawJsonValueAsync(json);
        

    }

}
