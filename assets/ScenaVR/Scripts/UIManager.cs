using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Referencias UI")]
    [SerializeField] private GameObject infoPanel;      // El panel que contiene el texto (puede ser el mismo objeto InfoText)
    [SerializeField] private TextMeshProUGUI infoText;  // Componente TMP del texto dinámico

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        // Opcional: DontDestroyOnLoad si cambias de escena
    }

    private void Start()
    {
        if (infoPanel != null)
            infoPanel.SetActive(false);
    }

    public void ShowInfo(string message)
    {
        if (infoText != null)
            infoText.text = message;
        if (infoPanel != null)
            infoPanel.SetActive(true);
    }

    public void HideInfo()
    {
        if (infoPanel != null)
            infoPanel.SetActive(false);
    }
}