using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Text.RegularExpressions;

public class TestOtherEye : MonoBehaviour
{
    public Button testOtherEye;

	void Start () {
		testOtherEye.onClick.AddListener(TaskOnClick);
	}

	void TaskOnClick(){
        SceneManager.LoadScene("Game-Initial");
    }
}
