using System.Collections;

using UnityEngine;

using TMPro;

public class GameManager : MonoBehaviour {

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

    [SerializeField]
    private float score;

    [SerializeField]
    private TextMeshProUGUI scoreText; 

    [SerializeField]
    private GameObject deadPanel; 

    private int currentLevel = 1;
    private int levelsToWin  = 2;

    void Awake() {
        if (Instance == null) {
            Instance = this;
        }
        DontDestroyOnLoad(transform.parent);
    }

    void Start(){
        SCManager.Instance.LoadScene("MainMenu");
    }

    // Update is called once per frame
    void Update() {
        switch (currentState) {
            case GameStates.MENU:

                break;

            case GameStates.LOADING:

                break;

            case GameStates.AWAIT:
                Time.timeScale = 0.0f;
                UpdateScores();

                if(deadPanel != null)
                    deadPanel.SetActive(false);

                SetGameState(GameStates.PLAYING);

                break;

            case GameStates.PLAYING:
                Time.timeScale = 1.0f;
                    
                UpdateScores();
                break;

            case GameStates.PAUSE:
                Time.timeScale = 0.0f;
                break;

            case GameStates.DEAD:
                Time.timeScale = 0.0f;

                if(deadPanel != null)
                    deadPanel.SetActive(true);
                break;
        }
    }

    private void FindComponents() {
        scoreText = GameObject.Find("ScoreText").GetComponent<TextMeshProUGUI>();
        //deadPanel = GameObject.Find("DeadPanel");
    }

    public void SetGameState(GameStates thisState) {
        this.currentState = thisState;
    }

    public GameStates GetGameState() {
        return currentState;
    }

    public void UpdateScores() {
        scoreText.text = $"{score}";
    }

    public void AddPoint(int amount) {
        score += amount;
    }
    
    public int GetCurrentLevel() {
        return currentLevel;
    }

    public void NextLevel() {
        if(currentLevel >= levelsToWin) { 
            SCManager.Instance.LoadScene($"GameWon"); 
            return;
        }

        currentLevel++;
        SCManager.Instance.LoadScene($"Level_{currentLevel}");
    }

    public void InitializeGame() {
        score = 0;
        LevelChange();
        AudioManager.Instance.PlayMusic("GameMusic");
    }

    public void LevelChange() {
        FindComponents();
        UpdateScores();
        SetGameState(GameStates.PLAYING);
    }
}


