using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
    [SerializeField] GameObject chipSetup;
    public GameObject Menu; // The name of the scene to load after the loading screen
    public GameObject loading; // The name of the scene to load after the loading screen
    public Image loadingBar; // Reference to the Image component representing the loading bar
    public float loadingTime;
    public GameObject loginBtn;
    public GameObject playGuestBtn;
    public GameObject loadingBarObject;
    public GameObject loadingBarObject2;
    public GameObject loginPanel;

    public InputField num;
    public InputField pass; 
    
    public InputField num2;
    public InputField pass2;


    public bool settingRoyalPanda;
    public GameObject Bg;
    public GameObject Bg1;
    private void OnEnable()
    {
        if (settingRoyalPanda)
            loginPanel.SetActive(false);
        else
        {
            loginBtn.SetActive(false);
            playGuestBtn.SetActive(false);
            loginPanel.SetActive(true);
        }
        if (settingRoyalPanda)
        {
            loginPanel.transform.GetChild(1).gameObject.SetActive(true);
            Bg.SetActive(false);
            Bg1.SetActive(true);
        }
        else
        {
            Bg1.SetActive(false);
            Bg.SetActive(true);
            loginPanel.transform.GetChild(0).gameObject.SetActive(true);
        }
        LoginManager.loginSuccess += LoadScene;
        LoginManager.loginOut += SetLogout;
    }
    private void OnDisable()
    {
        LoginManager.loginSuccess -= LoadScene;
        LoginManager.loginOut -= SetLogout;

    }
    //void Start()
    //{
    //    Menu.SetActive(false);
    //    loading.SetActive(true);
    //}
    void LoadScene()
    {
        StartCoroutine(LoadNextSceneAfterDelay(loadingTime));
    }
    IEnumerator LoadNextSceneAfterDelay(float delay)
    {
        loadingBarObject.SetActive(true);
        loadingBarObject2.SetActive(true);
        loginBtn.SetActive(false);
        playGuestBtn.SetActive(false);
        float timer = 0f;
        while (timer < delay)
        {
            // Update the fill amount of the loading bar based on the progress
            loadingBar.fillAmount = timer / delay;

            // Increment the timer by the time elapsed since the last frame
            timer += Time.deltaTime;

            yield return null;
        }

        // Ensure the loading bar is completely filled before loading the next scene
        loadingBar.fillAmount = 1f;

        loading.SetActive(false);
        //Menu.SetActive(true);
        chipSetup.SetActive(true);
        // Load the next scene
    }

    private void SetLogout()
    {
        if (settingRoyalPanda)
        {
            num2.text = string.Empty;
            pass2.text = string.Empty;
        }
        else
        {
            num.text = string.Empty;
            pass.text = string.Empty;
        }
       
        loadingBarObject.SetActive(false);
        loadingBarObject2.SetActive(false);
        //loginBtn.SetActive(true);
        //playGuestBtn.SetActive(true);
        loadingBar.fillAmount = 0f;
       
      
        if(settingRoyalPanda)
            loginPanel.transform.GetChild(1).gameObject.SetActive(true);
        else
        {
            loginPanel.transform.GetChild(0).gameObject.SetActive(true);
        }

        loading.SetActive(true);

    }
}
