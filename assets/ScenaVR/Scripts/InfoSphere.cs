using UnityEngine;

public class InfoSphere : MonoBehaviour
{
    [Header("Información de la esfera")]
    [SerializeField] private string infoMessage = "Información de esta sala.";

    // Métodos llamados por el CardboardReticlePointer
    private void OnPointerEnter()
    {
        if (UIManager.Instance != null)
            UIManager.Instance.ShowInfo(infoMessage);
    }

    private void OnPointerExit()
    {
        if (UIManager.Instance != null)
            UIManager.Instance.HideInfo();
    }

    // Método público para que tu compañero actualice el texto desde la BD
    public void SetInfoMessage(string newMessage)
    {
        infoMessage = newMessage;
    }
}