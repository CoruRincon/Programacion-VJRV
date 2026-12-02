using UnityEngine;

public class BugMotion : MonoBehaviour {
    [SerializeField] float bugSpeed = 5; // Variables privadas accesibles desde el inspector
    [SerializeField] GameObject target; // Referencias privadas accesibles desde el inspector

    private void Start() {
        // Cargamos la referencia al objeto que tenga la etiqueta Player
        // (previamente deberíamos haber asociado dicha etiqueta a la torreta)
        target = GameObject.FindGameObjectWithTag("Player");
    }


    private void Update() {

        // Restamos las posiciones del enemigo y del objetivo
        // para calcular la dirección hacia la que debe mirar (normalizada = magnitud 1)
        Vector2 direction = (target.transform.position - transform.position).normalized;

        transform.up = direction; // Hacemos que el enemigo mire al objetivo en todo momento

        // Ahora que el bicho ya mira todo el tiempo al objetivo
        // hay que iniciar el movimiento del mismo
        GetComponent<Rigidbody2D>().linearVelocity = direction * bugSpeed;
    }



    private void OnCollisionEnter2D(Collision2D other) {
        if (other != null && other.gameObject.CompareTag("Bullet")) {
            GameObject.Find("GameManager").GetComponent<GameManager>().kills++;
            GameObject.Find("GameManager").GetComponent<GameManager>().UpdateKills();
            bugSpeed = 0;
            GetComponent<Collider2D>().enabled = false;
            Destroy(gameObject, .75f);
        }
    }
}
