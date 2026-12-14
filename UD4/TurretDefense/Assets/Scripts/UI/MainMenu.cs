using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public void PlayGame() {
        SCManager.Instance.LoadScene("Game");
    }

    public void Exit() {
        Application.Quit();
    }
}
