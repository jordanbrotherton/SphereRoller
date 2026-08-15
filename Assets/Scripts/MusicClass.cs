using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class MusicClass : MonoBehaviour
{

    //===================
    //=   Music Class   =
    //===================
    //This manages the music, but also stores some global variables.
    //Basically the script that is used for stuff that needs to be kept across scenes.

    public AudioClip[] songs; //Song list.
    public bool isNoFail = false; //Is it a No Fail Run?
    public float timeRun; //Speedrun time.
    public bool isSpeedrun = false; //Is it a Speedrun?
    public bool isLoaded = false; //Prevents settings from reloading.
    public bool isTouch = false; //Touchscreen.

    //Used to keep it across scenes(?)
    private static MusicClass instance = null;
    public static MusicClass Instance
    {
        get { return instance; }
    }

    //Keeps the DJ between scenes.
    void Awake()
    {
        EnhancedTouchSupport.Enable();

        //Keeps the music playing between scenes.
        if (instance != null && instance != this) {
            Destroy(this.gameObject);
            return;
        } else {
            instance = this;
        }
        DontDestroyOnLoad(this.gameObject);
    }
    
    //Song queue.
    void Update(){
        //Triggers touch controls.
        if (Touch.activeFingers.Count > 0 && !isTouch){ isTouch = true; }

        //Plays a random song from the songs list.
        if(!GetComponent<AudioSource>().isPlaying){
        GetComponent<AudioSource>().clip = songs[Random.Range(0, songs.Length)];
        GetComponent<AudioSource>().Play();
        }
    }
}