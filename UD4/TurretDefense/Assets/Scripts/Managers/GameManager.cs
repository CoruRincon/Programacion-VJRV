using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] Texture2D cursorTarget;

    [SerializeField] TextMeshProUGUI textoDisparos;
    [SerializeField] TextMeshProUGUI textKills;

    public int disparos = 0;
    public int kills = 0;

    private void Start() {
        // Configuramos el cursor con el sprite de la mirilla
        Vector2 hotspot = new Vector2(cursorTarget.width / 2, cursorTarget.height / 2);
        Cursor.SetCursor(cursorTarget, hotspot, CursorMode.Auto);

        // Actualizamos la información
        UpdateDisparos();
        UpdateKills();
    }

    public void UpdateDisparos() {
        // Actualizamos el texto de las balas disparadas
        textoDisparos.text = "Disparos: " + disparos;
    }
    public void UpdateKills() {
        // Actualizamos el texto de las balas disparadas
        textKills.text = "Muertes: " + kills;
    }

}
