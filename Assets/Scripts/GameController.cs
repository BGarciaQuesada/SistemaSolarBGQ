using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    // [Esta clase maneja la lógica del juego]
    public TextMeshProUGUI targetNameText, scoreText, timerText;
    [SerializeField] private Image planetResult; // Imagen que se mostrará si falla el jugador
    private string targetPlanet;
    private int score = 0;
    
    [SerializeField] private AudioSource CorrectoDing;
    [SerializeField] private AudioSource IncorrectoDing;
    [SerializeField] private AudioSource GameOverDing;

    private List<string> searchOptions = new List<string>() {"Mercury","Venus","Earth","Mars","Jupiter",
        "Saturn","Uranus","Neptune"};
    // Sprites de los planetas en el mismo orden que searchOptions
    public List<Sprite> planetSprites = new List<Sprite>();
    private int targetsCompleted = 0;

    // Sistema por tiempo (como usamos deltaTime necesita ser float)
    public float timePerTarget = 20f;
    private float remainingTime = 0f; 

    // Estados
    private bool isGameOver = false;
    private bool acceptingInput = true;
    private bool isShowingAnswer = false;
    private Coroutine showAnswerCoroutine;

    void Start()
    {
        GenerateNextTarget();
        UpdateUI();
    }

    void Update()
    {
        if (isGameOver || !acceptingInput || isShowingAnswer) return;

        // Cuenta atrás
        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            // Tiempo agotado: mostrar respuesta y pasar al siguiente sin dar puntos
            acceptingInput = false;
            if (showAnswerCoroutine != null) StopCoroutine(showAnswerCoroutine);
            showAnswerCoroutine = StartCoroutine(ShowAnswerAndNext(2f, false));
        }

        // UpdateUI se tiene que llamar igualmente para actualizar el temporizador
        UpdateUI();
    }

    void UpdateUI()
    {
        if (isGameOver)
        {
            targetNameText.text = "¡FIN DEL JUEGO!";
            timerText.text = "¡TIEMPO!";
            scoreText.text = "Puntos: " + score;
            if (planetResult != null) planetResult.enabled = false;
            return;
        }

        if (isShowingAnswer)
        {
            targetNameText.text = targetPlanet + " era...";
            timerText.text = "¡TIEMPO!";
            scoreText.text = "Puntos: " + score;
            return;
        }

        // Estado normal: mostrar objetivo y temporizador
        targetNameText.text = "Busca " + targetPlanet;
        // Mostrar el tiempo como entero. Uso Mathf.CeilToInt para redondear hacia arriba
        timerText.text = "Tiempo: " + Mathf.CeilToInt(remainingTime) + "s";
        scoreText.text = "Puntos: " + score;
        if (planetResult != null) planetResult.enabled = false;
    }

    public void OnTargetFound(string targetRecognized)
    {
        // Volver si es Game Over, si no aceptamos input o si estamos mostrando la respuesta
        if (isGameOver || !acceptingInput || isShowingAnswer) return;

        if (targetRecognized == targetPlanet)
        {
            if (CorrectoDing) CorrectoDing.Play();
            // Acierto: sumar punto e ir al siguiente objetivo inmediatamente
            score++;
            // Cancelar cualquier coroutine pendiente de mostrar respuesta
            if (showAnswerCoroutine != null) StopCoroutine(showAnswerCoroutine);
            GenerateNextTarget();
            UpdateUI();
        }
        else
        {
            // Fallo: no se dan puntos, se muestra qué era y se pasa al siguiente tras un rato
            acceptingInput = false;
            if (showAnswerCoroutine != null) StopCoroutine(showAnswerCoroutine);
            showAnswerCoroutine = StartCoroutine(ShowAnswerAndNext(2f, false));
        }
        targetsCompleted++;
    }

    void GenerateNextTarget()
    {
        // Si ya completó todos los planetas, termina el juego
        if (targetsCompleted >= searchOptions.Count)
        {
            isGameOver = true;
            UpdateUI();
            TriggerGameOver();
            return;
        }

        int posRandom = Random.Range(0, searchOptions.Count);
        targetPlanet = searchOptions[posRandom];

        // Reiniciar temporizador
        remainingTime = timePerTarget;
        acceptingInput = true;
        isShowingAnswer = false;

        // Ocultar imagen de respuesta
        if (planetResult != null) planetResult.enabled = false;
    }
    
    System.Collections.IEnumerator ShowAnswerAndNext(float delaySeconds, bool gavePoint)
    {
        // Tanto si ha fallado como si se le ha acabado el tiempo se llama a esta coroutine, asi que...
        if (IncorrectoDing) IncorrectoDing.Play();

        isShowingAnswer = true;
        UpdateUI();

        // Mostrar sprite correspondiente si está configurado
        if (planetResult != null)
        {
            int idx = searchOptions.IndexOf(targetPlanet);
            Debug.Log("TargetPlanet: " + targetPlanet + ", idx: " + idx); // Comprobar índice
            if (idx >= 0 && idx < planetSprites.Count && planetSprites[idx] != null)
            {
                planetResult.sprite = planetSprites[idx];
                planetResult.enabled = true;
                Debug.Log("Sprite asignado: " + planetSprites[idx].name); // Comprobar que se asigna correctamente
            }
            else
            {
                planetResult.enabled = false;
                Debug.Log("No se pudo asignar sprite");
            }
        }

        yield return new WaitForSeconds(delaySeconds);

        // Ocultar sprite
        if (planetResult != null)
        {
            planetResult.enabled = false;
            planetResult.sprite = null;
        }

        isShowingAnswer = false;

        // Si no es game over, generamos el siguiente objetivo
        if (!isGameOver)
        {
            GenerateNextTarget();
            UpdateUI();
        }
    }

    void GameOver()
    {
        isGameOver = true;
        acceptingInput = false;
        isShowingAnswer = false;
        if (showAnswerCoroutine != null) StopCoroutine(showAnswerCoroutine);
        if (planetResult != null) planetResult.enabled = false;

        // Volver al menú tras unos segundos
        StartCoroutine(ReturnToMenuAfterDelay(3f));
    }

    System.Collections.IEnumerator ReturnToMenuAfterDelay(float delay)
    {
        if (GameOverDing) GameOverDing.Play();
        yield return new WaitForSeconds(delay);
        UnityEngine.SceneManagement.SceneManager.LoadScene("MenuScene");
    }


    public void TriggerGameOver()
    {
        GameOver();
    }    
}