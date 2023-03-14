using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Text.RegularExpressions;

public class Login : MonoBehaviour
{
    public Button login;
    public TMP_InputField fullName, dateOfBirth, eye;
    public TMP_Text errorEye, errorDOB, errorName;

	void Start () {
		login.onClick.AddListener(TaskOnClick);
	}

	void TaskOnClick(){
        bool eyeCheck = false;
        bool dobCheck = false;
        // check input for eye
        if(eye.text == "L" || eye.text == "R"){
            eyeCheck = true;
            errorEye.text = "";
        }
        else{
            errorEye.text = "Please input L for left or R for right";
        }

        // Validate if a string is a valid date format
        Regex validateDateRegex = new Regex("^[0-9]{1,2}\\/[0-9]{1,2}\\/[0-9]{4}$");
        if(validateDateRegex.IsMatch(dateOfBirth.text)){
            dobCheck = true;
            errorDOB.text = "";
        }
        else{
            errorDOB.text = "Please enter a valid date";
        }

        if(eyeCheck == true && dobCheck == true){
            SceneManager.LoadScene("Main Menu");
        }
    }
}
