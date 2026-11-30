using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] Texture2D cursorTarget;

    private void Start() {
        // Configuramos el cursor con el sprite de la mirilla
        Vector2 hotspot = new Vector2(cursorTarget.width / 2, cursorTarget.height / 2);
        Cursor.SetCursor(cursorTarget, hotspot, CursorMode.Auto);
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
