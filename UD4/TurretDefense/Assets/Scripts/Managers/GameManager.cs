using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public enum GameStates {
        MENU,
        LOADING,
        AWAIT,
        PLAYING,
        PAUSE,
        DEAD
    }

    [SerializeField]
    private GameStates currentState;


    [Header("UI")]
    // Referencias a objetos privados visibles desde el Inspector
    [SerializeField] GameObject HPBar; // Para referenciar el relleno de la barra de vida
    [SerializeField] GameObject dialoguesObject;
    [SerializeField] Texture2D cursorTarget;
    [SerializeField] TextMeshProUGUI textoDisparos;
    [SerializeField] TextMeshProUGUI textKills;
    [SerializeField] TextMeshProUGUI textTime;
    [SerializeField] GameObject itemButton_1;
    [SerializeField] GameObject itemButton_2;

    [Header("Player Parameters")]
    [SerializeField] Inventory inventario;

    // Variable pública para modificar desde cualquier script
    public float life = 100; // Vida que tiene el jugador en un momento determinado
    public float maxLife = 100; // Vida máxima del jugador

    public int disparos = 0;
    public int kills = 0;
    public int spikedballsCollected = 0;
    public int sawsCollected = 0;

    private bool canShoot = true;

    [Header("Enemy Parameters")]

    [SerializeField]
    private float timeToIncreaseSpawnRate;
    private float timePassed;

    private float totalTime;

    void Awake() {
        if (Instance == null) {
            Instance = this;
        }
        DontDestroyOnLoad(transform.parent);
    }

    void Start() {
        SCManager.Instance.LoadScene("MainMenu");
    }

    public void InitializeGame() {
        // Configuramos el cursor con el sprite de la mirilla
        Vector2 hotspot = new Vector2(cursorTarget.width / 2, cursorTarget.height / 2);
        Cursor.SetCursor(cursorTarget, hotspot, CursorMode.Auto);

        FindComponents();

        // Actualizamos la información

        SetGameState(GameStates.PLAYING);
    }

    public void SetGameState(GameStates thisState) {
        this.currentState = thisState;
    }

    public GameStates GetGameState() {
        return currentState;
    }

    void Update() {
        switch (currentState) {
            case GameStates.MENU:
                totalTime = 0.0f;

                break;

            case GameStates.LOADING:

                break;

            case GameStates.AWAIT:
                Time.timeScale = 0.0f;

                break;

            case GameStates.PLAYING:
                Time.timeScale = 1.0f;

                totalTime += Time.deltaTime;

                UpdateTime();

                HPBar.GetComponent<Image>().fillAmount = life / maxLife;

                // Código para probar que la barra de vida funciona
                //if (Input.GetKey(KeyCode.UpArrow)) life = life + 0.25f;
                //if (Input.GetKey(KeyCode.DownArrow)) life = life - 0.25f;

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
                            for (int i = 0; i < inventario.slots.Length; i++) {
                                if (!inventario.isFull[i]) { // Se pueden añadir items
                                    inventario.isFull[i] = true; // Ocupamos la posición
                                                                 // Instanciamos un botón en la posición del slot
                                    Instantiate(itemButton_1, inventario.slots[i].transform, false);
                                    Destroy(hit.collider.gameObject); // Destruimos el objeto
                                    DisableFire();
                                    if (spikedballsCollected == 0) {
                                        dialoguesObject.SetActive(true); // Activamos los diálogos
                                        GameObject.Find("DialogueSystem").GetComponent<DialogueController>().StartDialogue("spikedball_item");
                                    }

                                    spikedballsCollected++;

                                    AudioManager.Instance.PlayEffect("ItemPickup", false);

                                    break; // Salimos del bucle
                                }
                            }
                        }
                        if (hit.collider.CompareTag("sawblade_item") && !dialoguesObject.activeSelf) {
                            Debug.Log("¡¡DISCO DE SIERRA!!");
                            for (int i = 0; i < inventario.slots.Length; i++) {
                                if (!inventario.isFull[i]) { // Se pueden añadir items
                                    inventario.isFull[i] = true; // Ocupamos la posición
                                                                 // Instanciamos un botón en la posición del slot
                                    Instantiate(itemButton_2, inventario.slots[i].transform, false);
                                    Destroy(hit.collider.gameObject); // Destruimos el objeto
                                    DisableFire();
                                    if (sawsCollected == 0) {
                                        dialoguesObject.SetActive(true); // Activamos los diálogos
                                        GameObject.Find("DialogueSystem").GetComponent<DialogueController>().StartDialogue("sawblade_item");
                                    }

                                    sawsCollected++;

                                    AudioManager.Instance.PlayEffect("ItemPickup", false);

                                    break; // Salimos del bucle
                                }
                            }
                        }

                    }
                }
                break;

            case GameStates.PAUSE:
                Time.timeScale = 0.0f;
                break;

            case GameStates.DEAD:
                Time.timeScale = 0.0f;
                textKills.text = $"Muertes:\n {kills}";
                textoDisparos.text = $"Disparos:\n {disparos}";
                textTime.text = $"Tiempo:\n {totalTime.ToString("F2")}";
                break;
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
        if(textoDisparos != null)
            // Actualizamos el texto de las balas disparadas
            textoDisparos.text = "Disparos: " + disparos;
    }
    public void UpdateKills() {
        if (textKills != null)
            // Actualizamos el texto de las balas disparadas
            textKills.text = "Muertes: " + kills;
    }

    public void UpdateTime() {
        if (textTime != null)
            textTime.text = $"Tiempo {totalTime.ToString("F2")}";
    }

    public void TakeDamage(int damage) {
        life = Mathf.Clamp(life - damage, 0, maxLife);
        AudioManager.Instance.PlayEffectPlayer("Damage", false);
        if (life <= 0) {
            SetGameState(GameStates.AWAIT);
            SCManager.Instance.LoadScene("GameOver");
        }
    }

    // Método para añadir vida al Player
    public void Heal(int lifeRecovered) {
        life = Mathf.Clamp(life + lifeRecovered, 0, maxLife); ;
    }

    public void FindComponents() {
        inventario = GetComponent<Inventory>();

        inventario.slots[0] = GameObject.Find("Slot_1");
        inventario.slots[1] = GameObject.Find("Slot_2");

        HPBar = GameObject.Find("Fill");

        if (GameObject.Find("Ammo").TryGetComponent<TextMeshProUGUI>(out TextMeshProUGUI foundTextoDisparos)) {
            textoDisparos = foundTextoDisparos;
        }

        if(GameObject.Find("Kills").TryGetComponent<TextMeshProUGUI>(out TextMeshProUGUI foundTextKills)) {
            textKills = foundTextKills;
        }

        if(GameObject.Find("Time").TryGetComponent<TextMeshProUGUI>(out TextMeshProUGUI foundTextTime)) {
            textTime = foundTextTime;
        }

        if(GameObject.FindFirstObjectByType<DialogueController>(FindObjectsInactive.Include) != null)
            dialoguesObject = GameObject.FindFirstObjectByType<DialogueController>(FindObjectsInactive.Include).gameObject;
    }

}
