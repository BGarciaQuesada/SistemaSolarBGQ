using UnityEngine;
using Vuforia;

public class ImageTargetHandler : MonoBehaviour
{
    private ObserverBehaviour observerBehaviour; // Reconocimiento de imagenes
    private GameController gameController;
    private string lastRecognized; // Vamos a preeveer repeticiones
    void Start()
    {
        observerBehaviour = GetComponent<ObserverBehaviour>();
        gameController = FindFirstObjectByType<GameController>();
        if (observerBehaviour)
        {
            observerBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;
        }
    }

    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        // Si está TRACKED y no fue el último reconocido, notifica al GameController
        if (status.Status == Status.TRACKED)
        {
            if (gameController != null && lastRecognized != behaviour.TargetName)
            {
                gameController.OnTargetFound(behaviour.TargetName);
                lastRecognized = behaviour.TargetName;
            }
        }
        else
        {
            // Si pierde tracking, limpiamos el último reconocido asociado a este behaviour
            if (lastRecognized == behaviour.TargetName)
                lastRecognized = null;
        }
    }

    void OnDestroy()
    {
        if (observerBehaviour)
            observerBehaviour.OnTargetStatusChanged -= OnTargetStatusChanged;
    }
}
