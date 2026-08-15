using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.Animations;

public class PlayerController : MonoBehaviour
{
	//===================
	//=Player Controller=
	//===================
	//Manages the main gameplay, like sphere's controls, physics, game conditions, etc.

	//Components
	private MusicClass musicClass; //To manage touch UI globally.
    private Rigidbody playerRigidBody; //Player physics/movement.
	public PositionConstraint positionConstraint; //Camera lock. Disabled for game over.
	public LookAtConstraint lookAtConstraint; //Camera look lock, for game over.
	public Animator fadeAnimator; //Fade out/in animator.
	public Animator pauseAnimator; //Pause animator.
	private MenuController menuController; //Manages pausing with NIS.

	//Controls
	public InputAction restartAction; //Restart level.
	public InputAction pauseAction; //Pause game.
	public InputAction hDirections; //Horizontal.
	public InputAction vDirections; //Vertical.

	//GameObjects
	public GameObject goUI; //Start image.
	public GameObject fallUI; //Fall game over image.
	public GameObject timeUI; //Time out game over image.
	public GameObject winUI; //Win image.
	public GameObject pauseUI; //Pause menu.
	private GameObject activePauseUI; //Pause menu to destroy.
	public GameObject speedTextUI; //Speedrun timer.
	public GameObject touchCanvas; //Touch control canvas.
	public Text speedText; //Speedrun timer text.
	public Text timeText; //Timer text.

	//Floats
    public float speed = 9f; //Sphere speed.
	public float timeLimit = 60; //Time Limit. Varies by level.
	private float vertical; //Vertical movement.
	private float horizontal; //Horizontal movment.

	//Bools
	private bool over; //When it's gameover or finished, prevents player from moving.
	private bool started; //When the countdown ends, allows player to move.
	public bool paused; //If the game is paused.
	private bool finishedGame = false; //If the final level is finished.

	private Vector3 movement; //Movement Controls
	private int currentLevel; //The level the player is currently on.

    void Start()
    { 
		Time.timeScale = 1.0f;
		finishedGame = false;
		activePauseUI = Instantiate(pauseUI);
		activePauseUI.SetActive(false);

		//Gets the MusicClass.
		if(GameObject.Find("DJOriginal") != null){
			musicClass = GameObject.Find("DJOriginal").GetComponent<MusicClass>();
		}else{
			musicClass = GameObject.Find("DJ").GetComponent<MusicClass>();
		}

		//Gets components.
		menuController = gameObject.AddComponent(typeof(MenuController)) as MenuController;
		playerRigidBody = gameObject.GetComponent<Rigidbody>(); 

		//Adds to save file.
		currentLevel = SceneManager.GetActiveScene().buildIndex - 1;
		if(File.Exists(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments) + "/SphereLevel.txt")){
            if(SceneManager.GetActiveScene().buildIndex - 1 > Convert.ToInt16(File.ReadAllText(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments) + "/SphereLevel.txt"))){
				File.WriteAllText(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments) + "/SphereLevel.txt", currentLevel.ToString());
		}}else{
			File.WriteAllText(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments) + "/SphereLevel.txt", currentLevel.ToString());
		}

		movement = Vector3.zero;
		timeText.text = "Time Left - " + timeLimit + ".00";
		Invoke("ShowStart", 1); 
	}
	
	//NIS control management.
	void Awake() {
		//Restart Button
		restartAction.Enable();
		restartAction.performed += ctx => RestartLevel();

		//Pause Button
		pauseAction.Enable();
		pauseAction.canceled += ctx => menuController.ResumeGame();

		//Horizontal
		hDirections.Enable();
		hDirections.performed += ctx => horizontal = ctx.ReadValue<Vector2>().x; 
		hDirections.canceled += ctx => horizontal = ctx.ReadValue<Vector2>().x; 

		//Vertical
		vDirections.Enable();
		vDirections.performed += ctx => vertical = ctx.ReadValue<Vector2>().y;
		vDirections.canceled += ctx => vertical = ctx.ReadValue<Vector2>().y;
	}

    void Update()
    {
		//Touch Controls
		if(musicClass != null){
			if(musicClass.isTouch){
				touchCanvas.SetActive(true);
			}
		}

		//Speedrun timer code.
		if(GameObject.FindObjectOfType<MusicClass>().isSpeedrun){
			speedTextUI.SetActive(true);
		}else  speedTextUI.SetActive(false);

		//Used to stop the time when the final level is finished.
		if(GameObject.FindObjectOfType<MusicClass>().isSpeedrun && !finishedGame){
			GameObject.FindObjectOfType<MusicClass>().timeRun += Time.deltaTime;
			speedText.text = "Speedrun - " + GameObject.FindObjectOfType<MusicClass>().timeRun.ToString("F2");
		}

		//Countdown timer and movement code.
		if(started){
			if(timeLimit > 0 && !over){
				timeLimit -= Time.deltaTime;
				timeText.text = "Time Left - " + timeLimit.ToString("F2");

				float DisstanceToTheGround = GetComponent<Collider>().bounds.extents.y;
				bool IsGrounded = Physics.Raycast(transform.position, Vector3.down, DisstanceToTheGround + 0.1f);
				Vector3 force = new Vector3(horizontal * Time.deltaTime * speed, 0, vertical * Time.deltaTime * speed);
				if(IsGrounded){
					playerRigidBody.AddForce(force);
				}
			}else if (!over){
				//Time Over
				positionConstraint.constraintActive = false;
				lookAtConstraint.constraintActive = true;
				over = true;

				timeText.text = "Time Left - 0.00";
				timeUI.SetActive(true);

				Invoke("ShowFade", 1);
				Invoke("ResetLevel", 2);
			}
		}
    }

	//Shows the fade animation and queues the ResetLevel code.
	void RestartLevel(){
		Time.timeScale = 1.0f;
		ShowFade();
		if(this != null){
			Invoke("ResetLevel", 0.5f);
		}
	}

	//Pauses the game.
	public void Pause(){
		if(GameObject.FindObjectOfType<MusicClass>().isSpeedrun == false){
			pauseAnimator.Play("OpenPause");
			timeText.enabled = false;
			paused = true;
			Time.timeScale = 0.0f;
		}else SceneManager.LoadScene(0);
	}

	//Unpauses the game.
	public void Unpause(){
		pauseAnimator.Play("ClosePause");
		timeText.enabled = true;
		paused = false;
		Time.timeScale = 1.0f;
	}

	//When hitting triggers.
    private void OnTriggerEnter(Collider other) {
        switch(other.tag){
			//Fall out.
            case("Respawn"):
				if(!over){
					over = true;
					fallUI.SetActive(true);
					this.GetComponent<AudioSource>().Play();

					positionConstraint.constraintActive = false;
					lookAtConstraint.constraintActive = true;

					Invoke("ShowFade", 1);
					Invoke("ResetLevel", 2);
				}
                break;
			//Win
			case("Goal"):
				if(!over){
					over = true;

					positionConstraint.constraintActive = false;
					lookAtConstraint.constraintActive = true;

					Vector3 force = new Vector3(0, 1000, 0);
					playerRigidBody.AddForce(force);

					winUI.SetActive(true);
					other.gameObject.GetComponent<AudioSource>().Play();

					if(SceneManager.GetActiveScene().buildIndex != 13){
						Invoke("ShowFade", 1);
						Invoke("NextLevel", 2);
					}else{
						Invoke("ShowFade", 4);
						Invoke("NextLevel", 5);
						finishedGame = true;
					}
				}
				break;
        }
    }
	
	//These are used for Invokes, which are used for delayed actions to mostly support animations.

	//Resets the level
	void ResetLevel(){ DisableControls(); Time.timeScale = 1.0f; if(GameObject.FindObjectOfType<MusicClass>().isNoFail == false){SceneManager.LoadScene(SceneManager.GetActiveScene().name);}else{SceneManager.LoadScene(2);} }
	
	//Goes to the next level.
	void NextLevel(){ DisableControls(); Time.timeScale = 1.0f; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1); }

	//Shows the start animation.
	void ShowStart(){ 
		started = true;
		goUI.SetActive(true);
		Invoke("ClearStart", 1);
	 }

	//Hides it when the animation is over.
	void ClearStart(){ 
		goUI.SetActive(false);
	 }

	//Shows the fade out animation.
	 public void ShowFade(){
		 if(fadeAnimator != null){
		 	fadeAnimator.Play("Fade");
		 }
	 }
	 
	 //Disables the NIS controls, as NIS has some issues having them enabled between scene changes.
	 void DisableControls(){
		 pauseAction.Disable();
		 restartAction.Disable();
		 vDirections.Disable();
		 hDirections.Disable();
	 }
}