using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuLogic : MonoBehaviour
{

    private GameObject mainMenu;
    private GameObject optionsMenu;
    private GameObject loading;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainMenu = GameObject.Find("MainMenuCanvas");
        optionsMenu = GameObject.Find("OptionsCanvas");
        loading = GameObject.Find("LoadingCanvas");

        mainMenu.GetComponent<Canvas>().enabled = true;
        optionsMenu.GetComponent<Canvas>().enabled = false;
        loading.GetComponent<Canvas>().enabled = false;


    }

    public void StartButton()
    {
        loading.GetComponent<Canvas>().enabled = true;
        SceneManager.LoadScene("SampleScene");

    }

    public void OptionsButton()
    {
        mainMenu.GetComponent<Canvas>().enabled = false;
        optionsMenu.GetComponent<Canvas>().enabled = true;

    }

    public void QuitButton()
    {
        Application.Quit();
    }

    public void ReturnToMainMenuButton()
    {
        mainMenu.GetComponent<Canvas>().enabled = true;
        optionsMenu.GetComponent<Canvas>().enabled = false;

    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
