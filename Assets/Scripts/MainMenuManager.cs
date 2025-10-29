using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject panelMenuMain;
    public GameObject panelTutorial;

    [Header("Game Scene")]
    public string scene = "GameScene";

    void Start()
    {
        // Al iniciar mostrar solo menu principal
        panelMenuMain.SetActive(true);
        panelTutorial.SetActive(false);
    }

    public void Play()
    {
        // Cargar la escena del juego
        SceneManager.LoadScene(scene);
    }

    public void ShowTutorial()
    {
        // Mostrar panel de instrucciones
        panelMenuMain.SetActive(false);
        panelTutorial.SetActive(true);
    }

    // Lo pongo aquí en lugar de tutorial porque este controla los paneles...
    public void ReturnMainMenu()
    {
        // Ocultar panel de instrucciones
        panelMenuMain.SetActive(true);
        panelTutorial.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
