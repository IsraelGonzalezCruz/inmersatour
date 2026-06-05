using UnityEngine;

public class EditorCameraLook : MonoBehaviour
{
    [Header("Teclas de rotación")]
    [SerializeField] private KeyCode leftKey = KeyCode.LeftArrow;
    [SerializeField] private KeyCode rightKey = KeyCode.RightArrow;
    [SerializeField] private KeyCode upKey = KeyCode.UpArrow;     // mirar arriba
    [SerializeField] private KeyCode downKey = KeyCode.DownArrow; // mirar abajo

    [Header("Velocidad de giro (grados/segundo)")]
    [SerializeField] private float horizontalSpeed = 90f;
    [SerializeField] private float verticalSpeed = 60f;

    [Header("Límites verticales (ángulo de inclinación)")]
    [SerializeField] private float minPitch = -80f;
    [SerializeField] private float maxPitch = 80f;

    private float currentYaw = 0f;
    private float currentPitch = 0f;

    private void Start()
    {
        // Sincronizar ángulos iniciales con la rotación actual de la cámara
        Vector3 euler = transform.eulerAngles;
        currentYaw = euler.y;
        currentPitch = euler.x; // puede estar en rango 0-360, lo convertimos luego
        if (currentPitch > 180f) currentPitch -= 360f;
    }

    private void Update()
    {
        // Leer entrada de teclado
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(leftKey))  horizontal -= 1f;
        if (Input.GetKey(rightKey)) horizontal += 1f;
        if (Input.GetKey(upKey))    vertical += 1f;
        if (Input.GetKey(downKey))  vertical -= 1f;

        // Calcular nuevos ángulos
        currentYaw += horizontal * horizontalSpeed * Time.deltaTime;
        currentPitch += vertical * verticalSpeed * Time.deltaTime;

        // Limitar la inclinación vertical
        currentPitch = Mathf.Clamp(currentPitch, minPitch, maxPitch);

        // Aplicar rotación
        transform.rotation = Quaternion.Euler(currentPitch, currentYaw, 0f);
    }
}