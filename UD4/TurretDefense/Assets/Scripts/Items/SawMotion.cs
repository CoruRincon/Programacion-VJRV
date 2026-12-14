using UnityEngine;

public class SawMotion : MonoBehaviour
{
    [SerializeField] float sawMotionSpeed = 2.0f;

    void Start() {
        // Obtenemos la coordenada X del Player
        float xCoord = GameObject.FindGameObjectWithTag("Player").transform.position.x;

        // Posicionamos la trampa a la misma altura del Player
        transform.position = new Vector3(xCoord, transform.position.y, transform.position.z);
    }

    private void Update() {
        // Movemos el objeto utiliza el método Translate
        transform.Translate(Vector3.right * sawMotionSpeed * Time.deltaTime);
    }

    private void OnBecameInvisible() {
        // Destruir el gameObject asociado a este script
        Destroy(gameObject);
    }


}
