using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("UI")]
    // Referencias a objetos privados visibles desde el Inspector
    [SerializeField] GameObject HPBar; // Para referenciar el relleno de la barra de vida
    [SerializeField] GameObject dialoguesObject;
    [SerializeField] Texture2D cursorTarget;
    [SerializeField] TextMeshProUGUI textoDisparos;
    [SerializeField] TextMeshProUGUI textKills;

    [Header("Player Parameters")]
    // Variable pública para modificar desde cualquier script
    public float life = 100; // Vida que tiene el jugador en un momento determinado
    public float maxLife = 100; // Vida máxima del jugador

    public int disparos = 0;
    public int kills = 0;

    private bool canShoot = true;

    [Header("Enemy Parameters")]

    [SerializeField]
    private float timeToIncreaseSpawnRate;
    private float timePassed;

    private void Start() {
        // Configuramos el cursor con el sprite de la mirilla
        Vector2 hotspot = new Vector2(cursorTarget.width / 2, cursorTarget.height / 2);
        Cursor.SetCursor(cursorTarget, hotspot, CursorMode.Auto);

        // Actualizamos la información
        UpdateDisparos();
        UpdateKills();
    }

    void Update() {

        HPBar.GetComponent<Image>().fillAmount = life / maxLife;

        // Código para probar que la barra de vida funciona
        if (Input.GetKey(KeyCode.UpArrow)) life = life + 0.25f;
        if (Input.GetKey(KeyCode.DownArrow)) life = life - 0.25f;

        if (timePassed >= timeToIncreaseSpawnRate) {
            GameObject.Find("SpawnPoint").GetComponent<Spawner>().IncreaseSpawnRate();
            timePassed = 0;
        }

        timePassed += Time.deltaTime;

        // Verificar si se ha hecho clic con el botón izquierdo del ratón
        if (Input.GetMouseButtonDown(0)) {

            // Obtener la posición del clic en la pantalla
            Vector3 clicPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            // Crear un RaycastHit2D para almacenar la información de colisión 2D
            // Desde la posición en la que se hizo clic en la dirección 0, 0, 0
            // por lo tanto el Raycast será un diminuto punto que detecta la colisión
            RaycastHit2D hit = Physics2D.Raycast(clicPosition, Vector2.zero);

            // Verificar si ha golpeado un objeto
            if (hit.collider != null) {
                // Filtrar los objetos que interesan según su etiqueta
                if (hit.collider.CompareTag("spikedball_item") && !dialoguesObject.activeSelf) {
                    Debug.Log("¡¡BOLA CON PINCHOS!!");
                    Destroy(hit.collider.gameObject);
                    DisableFire();
                    dialoguesObject.SetActive(true); // Activamos el sistema de diálogos
                                                     // Comenzamos a mostrar el texto que corresponda
                    GameObject.Find("DialogueSystem").GetComponent<DialogueController>().StartDialogue("spikedball_item");
                }
                if (hit.collider.CompareTag("sawblade_item") && !dialoguesObject.activeSelf) {
                    Debug.Log("¡¡DISCO DE SIERRA!!");
                    Destroy(hit.collider.gameObject);
                    DisableFire();
                    dialoguesObject.SetActive(true); // Activamos el sistema de diálogos
                                                     // Comenzamos a mostrar el texto que corresponda
                    GameObject.Find("DialogueSystem").GetComponent<DialogueController>().StartDialogue("sawblade_item");
                }

            }
        }
    }

    public void DisableFire() {
        canShoot = false;
    }

    // ---------------------------------------
    // Método para activar los disparos
    // ---------------------------------------
    public void EnableFire() {
        canShoot = true;
    }

    // -------------------------------------------------
    // Método para devolver si se puede disparar o no
    // -------------------------------------------------
    public bool GetShootingStatus() {
        return canShoot;
    }

    public void UpdateDisparos() {
        // Actualizamos el texto de las balas disparadas
        textoDisparos.text = "Disparos: " + disparos;
    }
    public void UpdateKills() {
        // Actualizamos el texto de las balas disparadas
        textKills.text = "Muertes: " + kills;
    }
    public void TakeDamage(int damage) {
        life = Mathf.Clamp(life - damage, 0, maxLife);
    }

    // Método para añadir vida al Player
    public void Heal(int lifeRecovered) {
        life = life = Mathf.Clamp(life + lifeRecovered, 0, maxLife); ;
    }


}
