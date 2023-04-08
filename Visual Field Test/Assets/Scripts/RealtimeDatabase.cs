using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase;
using Firebase.Database;
using TMPro;
using System;
using UnityEngine.SceneManagement;

public class RealtimeDatabase : MonoBehaviour
{
    public TMP_InputField nameInput;
    public TMP_InputField DOBInput;
    public TMP_InputField hospitalNumInput;
    public TMP_InputField eyeInput;

    private string clientID;
    private DatabaseReference reference;

    void Start()
    {
        reference = FirebaseDatabase.DefaultInstance.RootReference;
    }

    public void CreateClient()
    {
        Client newClient = new Client(nameInput.text, DOBInput.text, hospitalNumInput.text, eyeInput.text);
        string json = JsonUtility.ToJson(newClient);
        

        reference.Child("client" + System.Guid.NewGuid()).SetRawJsonValueAsync(json);
    }

    public void moveToMain()
    {
        SceneManager.LoadScene("Main Menu");
    }


}
