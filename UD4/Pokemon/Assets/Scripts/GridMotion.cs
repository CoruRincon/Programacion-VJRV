using System.Collections;

using UnityEngine;

public class GridMotion : MonoBehaviour {
    Vector2 targetPosition;
    // Creamos dos variables para leer el Input de los ejes de movimiento
    float xInput, yInput;
    [SerializeField] float moveTime = 0.15f;
    // Variable booleana para garantizar que el personaje se mueve por las casillas de una en una
    private bool isMoving;

    private Animator anim;

    private void Start() {
        anim = GetComponent<Animator>();
    }

    private void Update() {
        // La diferencia entre GetAxisRaw y GetAxis es que GetAxisRaw
        // no devuelve valores intermedios (-1, 0, 1)
        xInput = Input.GetAxisRaw("Horizontal");
        yInput = Input.GetAxisRaw("Vertical");
        // Detectamos si se ha pulsado alguna de las flechas y teniendo en cuenta
        // que el personaje no se esté moviendo ya. En ese caso habrá que esperar.
        if ((xInput != 0 || yInput != 0) && !isMoving) {
            // Ahora debemos averiguar cuál es la posición a la que queremos ir
            targetPosition = CalcularTarget(); // Devuelve la posición hacia la que ir
                                               // Verificamos que nos podamos mover porque no haya collider en la posición objetivo
            if (CanMoveToTargetPosition(targetPosition)) {
                StartCoroutine("Move");
            } else {
                UpdateAnimationLayer(new Vector2(xInput, yInput));
            }
        }
        anim.SetBool("isMoving", isMoving);    
    }

    Vector2 CalcularTarget() {
        // Variable local para guardar la posición objetivo
        Vector2 posicionDestino = transform.position;
        // Verificamos si se quiere mover a la derecha y le sumamos una unidad del mundo
        if (xInput == 1) posicionDestino = (Vector2)transform.position + Vector2.right;
        // Verificamos si se quiere mover a la izquierda y le restamos una unidad del mundo
        else if (xInput == -1) posicionDestino = (Vector2)transform.position + Vector2.left;
        // Verificamos si se quiere mover hacia arriba y le sumamos una unidad del mundo
        else if (yInput == 1) posicionDestino = (Vector2)transform.position + Vector2.up;
        // Verificamos si se quiere mover hacia abajo y le restamos una unidad del mundo
        else if (yInput == -1) posicionDestino = (Vector2)transform.position + Vector2.down;
        return posicionDestino; // Devolvemos la posición objetivo
    }

    void UpdateAnimationLayer(Vector2 lastDirection) {

        if (lastDirection == Vector2.zero) {
            return;
        }

        anim.SetLayerWeight(1, 0.0f);
        anim.SetLayerWeight(2, 0.0f);
        anim.SetLayerWeight(3, 0.0f);
        anim.SetLayerWeight(4, 0.0f);

        switch(lastDirection) {
            case Vector2 v when v.Equals(Vector2.up):
                anim.SetLayerWeight(1, 1.0f);
            break;
            case Vector2 v when v.Equals(Vector2.left):
                anim.SetLayerWeight(2, 1.0f);
            break;
            case Vector2 v when v.Equals(Vector2.right):
                anim.SetLayerWeight(3, 1.0f);
            break;
            case Vector2 v when v.Equals(Vector2.down):
                anim.SetLayerWeight(4, 1.0f);
            break;
        }
        
    }

    bool CanMoveToTargetPosition(Vector2 targetPosition) {
        // OverlapCircle detecta colisiones sobre un área circular dibujada
        // en las coordenadas pasadas y con el radio que se especifique
        if (Physics2D.OverlapCircle(targetPosition, 0.15f) == null) return true;
        else return false; // Si el área detecta una colisión devuelve falso
    }


    // Corrutina para desplazar automáticamente al personaje desde la posición inicial hasta la
    // posición final. Se ejecutará poco a poco mientras continúa el bucle principal del juego.
    IEnumerator Move() {
        isMoving = true; // Indicamos que el personaje ha iniciado el movimiento
        float timeElapsed = 0; // Contabilizamos el tiempo que va pasando mientras se mueve
        Vector2 startPosition = transform.position; // Guardamos la posición de partida

        Vector2 dir = (targetPosition - startPosition).normalized;

        UpdateAnimationLayer(dir);

        // Comprobamos si el tiempo transcurrido todavía no ha alcanzado el tiempo máximo
        while (timeElapsed < moveTime) {
            // Lerp devuelve el primer valor si el tercer parámetro es 0. Devolverá el
            // segundo cuando el tercer parámetro sea 1. Los valores entre 0 y 1 los interpola.
            // Es decir: genera posiciones intermedias entre la startPosition y la targetPosition
            transform.position = Vector2.Lerp(startPosition, targetPosition, timeElapsed / moveTime);
            timeElapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = targetPosition; // Acoplamos a la posición final para evitar desajustes
        isMoving = false;
    }
}
