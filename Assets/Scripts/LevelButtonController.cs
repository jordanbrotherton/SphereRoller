using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;
using System;

public class LevelButtonController : MonoBehaviour
{

	//===========================
	//= Level Button Controller =
	//===========================
    //Manages the level select buttons and some random menu elements.

    public int levelNumber; //Level the button is representing.
    private Button button; //The item's button.
    private Text buttonText; //The button's text.
    public GameObject fadeCanvas; //Fade UI.
    public Animator lsAnimator; //Level Select
    public bool isLSOpen = false; //Level Select Open

    //Inits the level button.
    void Start()
    {
        //Sets up the level select button.
        button = gameObject.GetComponent<Button>();
        buttonText = GetComponentInChildren<Text>();
        if(levelNumber != -1 && levelNumber != 0 && levelNumber != 100){
            buttonText.text = levelNumber.ToString();
        }
        if(File.Exists(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments) + "/SphereLevel.txt")){
            if(levelNumber <= Convert.ToInt16(File.ReadAllText(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments) + "/SphereLevel.txt"))){
                button.interactable = true;
            }
        }
        
        //Manages the level select pause item in No Fail mode.
        if(GameObject.FindObjectOfType<MusicClass>().isNoFail == true && levelNumber == 100){
            button.interactable = false;
            buttonText.text = "Level Select is Disabled!";
        }else if(levelNumber == 0 || levelNumber == 100){
            button.interactable = true;
        }
        isLSOpen = false;
    }

    //Starts the level and plays the animation.
    public void OpenLevel(){
        Time.timeScale = 1.0f; FadeOut(); Invoke("OpenLevel1", 0.5f); GameObject.FindObjectOfType<PlayerController>().paused = false;
        if(GameObject.Find("Button (1)").GetComponent<LevelButtonController>().isLSOpen == true){
            GameObject.Find("LSImage").GetComponent<Animator>().Play("LSClose");
            GameObject.Find("Button (1)").GetComponent<LevelButtonController>().isLSOpen = false;
        }
        GameObject.Find("PauseImage").GetComponent<Animator>().Play("ClosePause");
    }

    //Loads the level when the animation is finished.
    public void OpenLevel1()
    {
        if(levelNumber == 100){
            if(isLSOpen == false){lsAnimator.Play("LSOpen"); isLSOpen = true;} else if(isLSOpen == true){lsAnimator.Play("LSClose"); isLSOpen = false;}
        }else
        {
            SceneManager.LoadScene(levelNumber + 1);
            Time.timeScale = 1.0f; 
        }
    }

    //Starts the fadeout animation.
    public void FadeOut(){Instantiate(fadeCanvas);}
}
