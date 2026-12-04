using UnityEngine;

public class BulletController : MonoBehaviour
{
    void Start() {
        GameObject.Find("GameManager").GetComponent<GameManager>().disparos++;
        GameObject.Find("GameManager").GetComponent<GameManager>().UpdateDisparos();
    }

    private void OnBecameInvisible() {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other) {

        if (other != null)
            if (other.CompareTag("Enemy")) {
                GameObject.Find("SpawnPoint").GetComponent<Spawner>().IncreaseBugSpeed();
                Destroy(gameObject);
            }
    }

}
