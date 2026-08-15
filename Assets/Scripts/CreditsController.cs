using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CreditsController : MonoBehaviour
{

    //====================
	//=Credits Controller=
	//====================
    //Essentially just a timer for the end credits.

    public Animator fadeAnimator; //Fade in/out animator.

    void Start()
    {
        //When the credits are finished (~45 seconds), goes back to menu.
        Invoke("BackToMenu", 45);
    }

    //Fade animation for credits ending.
    void BackToMenu(){
        Invoke("ShowFade", 1);
        Invoke("NextLevel", 2);
    }

    //Shows the fade.
    public void ShowFade(){
		 if(fadeAnimator != null){
		 	fadeAnimator.Play("Fade");
		 }
    }

    //Goes to the title screen.
    void NextLevel(){ Time.timeScale = 1.0f; SceneManager.LoadScene(0); }
}
