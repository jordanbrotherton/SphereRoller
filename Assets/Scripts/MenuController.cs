using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{

	//===================
	//= Menu Controller =
	//===================
    //Manages several menu items and buttons.

    //Variables
    private bool paused; //Is it paused.
    public PlayerController player; //Player.
    public GameObject fadeCanvas; //Fade out UI.
    private int level1; //Level to use after animation.
    public MusicClass musicClass; //DJ.
	public Animator lsAnimator; //Level Select
    public Animator settingsAnimator; //Settings Menu
    public bool isSettingsOpen = false; //Settings Open
    public bool isLSOpen = false; //Level Select Open

    //Inits the variables and DJ.
    void Start(){ paused = false; musicClass = GameObject.FindObjectOfType<MusicClass>(); }

    //Level Select Open
	public void LevelSelect() { musicClass.isNoFail = false; musicClass.isSpeedrun = false; if(isLSOpen == false && isSettingsOpen == false){lsAnimator.Play("LSOpen"); isLSOpen = true;} else if(isLSOpen == true){lsAnimator.Play("LSClose"); isLSOpen = false;} }

    //Goes to the next level.
    public void NextLevel(){FadeOut(); Invoke("NextLevel2", 0.5f); }

    //Starts a No Fail Run.
    public void NoFailStart(){FadeOut(); musicClass.isSpeedrun = false; musicClass.isNoFail = true; Invoke("NoFail2", 0.5f);}

    //Starts a Speedrun.
    public void SpeedStart(){FadeOut(); musicClass.isNoFail = false; musicClass.isSpeedrun = true; musicClass.timeRun = 0f; Invoke("NoFail2", 0.5f);}

    //Goes to the next level after the first one's animation.
	public void NextLevel2(){ Time.timeScale = 1.0f; if(SceneManager.GetActiveScene().buildIndex + 1 == 1){musicClass.isNoFail = false; musicClass.isSpeedrun = false;} SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1); }

    //Starts an advanced run after the first one's animation.
    public void NoFail2(){ Time.timeScale = 1.0f; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 2); }

    //Loads a custom level.
    public void LoadLevel(int level){level1 = level; FadeOut(); Invoke("LoadLevel2", 0.5f);}
    
    //Loads a custom level after the animation.
    public void LoadLevel2(){ SceneManager.LoadScene(level1); }

    //Closes the game to desktop.
    public void ExitGame(){ Application.Quit(); }

    //Resumes the game after pausing.
    public void ResumeGame(){
         player = GameObject.FindObjectOfType<PlayerController>(); 
         if(!paused){ 
            player.Pause();
            paused = true;
         }else{
            player.Unpause();
            if(paused == false) GameObject.Find("LSImage").GetComponent<Animator>().Play("LSClose");
		    GameObject.Find("Button (1)").GetComponent<LevelButtonController>().isLSOpen = false;
            paused = false;
         }
    }

    //Loads the Settings Window.
    public void OpenSettings()
    {
        if(!isLSOpen){
            if(isSettingsOpen == false && isLSOpen == false){settingsAnimator.Play("LSOpen"); isSettingsOpen = true;} else if(isSettingsOpen == true){settingsAnimator.Play("LSClose"); isSettingsOpen = false;}
        }
    }

    //Starts the fade out.
    public void FadeOut(){ Instantiate(fadeCanvas); }

    //Gets the player ready for a restart.
    public void RestartLevel(){
        player = GameObject.FindObjectOfType<PlayerController>();
        player.restartAction.Disable(); 
        player.pauseAction.Disable(); 
		Time.timeScale = 1.0f;
		player.ShowFade();
	}

    //Restarts the level.
    void ResetLevel(){ Time.timeScale = 1.0f; SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
}