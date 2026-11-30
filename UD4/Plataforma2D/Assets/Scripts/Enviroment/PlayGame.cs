using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayGame : MonoBehaviour
{

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return)){
            Scene m_Scene = SceneManager.GetActiveScene();
            switch(m_Scene.name) {
                case "MainMenu":
                    SCManager.Instance.LoadScene("Level_1");
                break;

                case "GameOver":
                    SCManager.Instance.LoadScene("MainMenu");
                break;

                case "GameWon":
                    SCManager.Instance.LoadScene("MainMenu");
                break;
                
            }
        }
    }
}
