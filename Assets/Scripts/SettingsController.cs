using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using UnityEngine;
using UnityEngine.UI;

public class SettingsController : MonoBehaviour
{
    //=====================
	//=Settings Controller=
	//=====================
    //Manages the graphics settings.

    Resolution[] resolutions; //List of screen resolutions.
    public Dropdown resDropdown; //Resolution dropdown.
    public Toggle fullscreen; //Fullscreen check toggle.
    public Toggle qualitySettings; //Quality check toggle.
    public Material sphereMat; //Sphere material (for SphereTexture.png)

    // Start is called before the first frame update
    void Start()
    {
        //Resolution Init
        resDropdown.ClearOptions();
        List<string> options = new List<string>();
        resolutions = Screen.resolutions;
        int currentResolutionIndex = 0;
        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = resolutions[i].width + " x " + resolutions[i].height;
            options.Add(option);
            if (resolutions[i].width == Screen.width && resolutions[i].height == Screen.height)
                currentResolutionIndex = i;
        }
        resDropdown.AddOptions(options);
        resDropdown.RefreshShownValue();

        //Loading Settings
        LoadSettings(currentResolutionIndex);

        //Custom Sphere Textures
        if(File.Exists(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments) + "/SphereTexture.png")){
            byte[] texData = File.ReadAllBytes(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments) + "/SphereTexture.png");
            Texture2D customTex = new Texture2D(2,2);
            customTex.LoadImage(texData);
            sphereMat.mainTexture = customTex;
        }
    }

    //Loads the settings from ~/Documents/SphereSettings.txt
    public void LoadSettings(int curResInx){
        if(!GameObject.FindObjectOfType<MusicClass>().isLoaded){
            if(File.Exists(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments) + "/SphereSettings.txt")){
                string[] lines = File.ReadAllLines(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments) + "/SphereSettings.txt");
                qualitySettings.isOn = Convert.ToBoolean(Convert.ToInt32(lines[0]));
                QualitySettings.SetQualityLevel(Convert.ToInt32(lines[0]));
                resDropdown.value = Convert.ToInt32(lines[1]);
                Screen.fullScreen = Convert.ToBoolean(Convert.ToInt32(lines[2]));
            }else{
                resDropdown.value = curResInx;
            }
            GameObject.FindObjectOfType<MusicClass>().isLoaded = true;
        }else{
            resDropdown.value = curResInx;
            qualitySettings.isOn = Convert.ToBoolean(QualitySettings.GetQualityLevel());
            fullscreen.isOn = Screen.fullScreen;
        }
    }

    //Saves the settings to ~/Documents/SphereSettings.txt
    public void SaveSettings(){
        String settings = (qualitySettings.isOn ? 1 : 0).ToString() + "\n" + resDropdown.value.ToString() + "\n" + Convert.ToInt32(Screen.fullScreen).ToString() + "\n";
        File.WriteAllText(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments) + "/SphereSettings.txt", settings);
    }

    //Fullscreen toggle
    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

    //Resolution dropdown select
    public void SetRes(int resIndex){
        Resolution resolution = resolutions[resIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
    }

    //Quality toggle
    public void SetQuality(bool quality){
        QualitySettings.SetQualityLevel(quality ? 1 : 0);
    }
}
