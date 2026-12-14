using UnityEngine;

public class SpikedballMotion : MonoBehaviour
{
    [SerializeField] float rotationForce = 30f;
    [SerializeField] float lifeSpan = 5f;

    GameObject forcePointRef;
    private float time;


    void Start() {
        // Obtenemos la referencia al objeto sobre el
        // que se aplicará la fuerza
        forcePointRef = GameObject.Find("ForcePoint");
    }

    void Update() {
        // Aplica una fuerza en la dirección local que apunta a la derecha (como al
        // cambiar la rotación la dirección también lo hace, funcionará perfectamente)
        forcePointRef.GetComponent<Rigidbody2D>().linearVelocity = forcePointRef.transform.right * rotationForce;

        time += Time.deltaTime;

        // Comprobamos si se ha alcanzado el tiempo de vida y si lo hizo se
        // destruirá el gameObject de la trampa
        if (time >= lifeSpan) Destroy(gameObject);
    }

}
