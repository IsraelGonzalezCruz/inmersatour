using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private Transform destinationSpawn;
    [SerializeField] private float gazeTime = 2f;

    private Transform playerCamera;
    private bool isGazing = false;
    private float gazeTimer = 0f;

    private void Start()
    {
        playerCamera = Camera.main?.transform;
        if (playerCamera == null)
            Debug.LogError("DoorTrigger: No se encontró la cámara principal.");
    }

    private void Update()
    {
        if (isGazing)
        {
            gazeTimer += Time.deltaTime;
            if (gazeTimer >= gazeTime)
            {
                Teleport();
                isGazing = false;
                gazeTimer = 0f;
            }
        }
    }

    // Estos métodos son llamados por el CardboardReticlePointer vía SendMessage
    private void OnPointerEnter()
    {
        isGazing = true;
        gazeTimer = 0f;
    }

    private void OnPointerExit()
    {
        isGazing = false;
        gazeTimer = 0f;
    }

    private void Teleport()
    {
        if (FadeManager.Instance != null && playerCamera != null && destinationSpawn != null)
        {
            FadeManager.Instance.FadeAndTeleport(playerCamera, destinationSpawn);
        }
        else
        {
            Debug.LogWarning("Faltan referencias para teletransportar.");
        }
    }
}