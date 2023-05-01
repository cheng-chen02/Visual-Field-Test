using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Firebase.Auth;
using UnityEngine.SceneManagement;
using Firebase.Extensions;

public class AuthController : MonoBehaviour
{
    public TMP_Text emailInput, passwordInput;

    public void Login()
    {
        FirebaseAuth.DefaultInstance.SignInWithEmailAndPasswordAsync(emailInput.text, passwordInput.text).ContinueWithOnMainThread((task => {


            if (task.IsCanceled)
            {
                return;
            }
            if (task.IsFaulted)
            {
                Firebase.FirebaseException e = task.Exception.Flatten().InnerExceptions[0] as Firebase.FirebaseException;

                GetErrorMessage((AuthError)e.ErrorCode);

                return;
            }
            if (task.IsCompleted)
            {
                print("Login Successful");
                Application.OpenURL("https://console.firebase.google.com/project/visual-field-test-d464e/database/visual-field-test-d464e-default-rtdb/data");
                SceneManager.LoadScene("ClientInfo");
            }


        }));



    }

    public void RegisterUser()
    {
        FirebaseAuth.DefaultInstance.CreateUserWithEmailAndPasswordAsync(emailInput.text, passwordInput.text).ContinueWith((task => {

            if(emailInput.text.Equals("") && passwordInput.text.Equals(""))
            {
                print("Please enter an email and password to register");
                return;
            }

            if (task.IsCanceled)
            {
                return;
            }

            if (task.IsFaulted)
            {
                Firebase.FirebaseException e = task.Exception.Flatten().InnerExceptions[0] as Firebase.FirebaseException;

                GetErrorMessage((AuthError)e.ErrorCode);

                return;
            }

            if (task.IsCompleted)
            {
                print("Registration Complete");
            }
            

       }));



    }

    void GetErrorMessage(AuthError errorCode)
    {
        string msg = "";
        msg = errorCode.ToString();

        print(msg);
    }
    
}
