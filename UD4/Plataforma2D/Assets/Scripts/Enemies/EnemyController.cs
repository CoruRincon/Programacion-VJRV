using Unity.VisualScripting;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public enum EnemyTypes {
        BULK,
        DISCORD,
        CHANGELING
    }

    [SerializeField]
    EnemyTypes enemyType;

    [SerializeField] float speed; // Referencia a la velocidad de movimiento
    [SerializeField] Rigidbody2D rb; // Referencia al Rigidbody2D
    [SerializeField] float distance; // Referencia a la distancia máxima de movimiento
    Vector2 originalPosition; // Posición original del enemigo
    [SerializeField]
    bool rightMotion = true;

    [SerializeField]
    float rayLength = 1f;
    [SerializeField]
    LayerMask groundLayer;

    [SerializeField]
    float heightOffset;

    bool stomped = false;

    [SerializeField]
    string deadSound;

    [SerializeField]
    bool vertical;

    public void Start() {
        // Obtenemos la posición original del enemigo
        originalPosition = transform.position;

        if (TryGetComponent<Animator>(out Animator anim)) {

            switch(enemyType){
                case EnemyTypes.BULK:
                    anim.SetLayerWeight(1, 1.0f);
                break;

                case EnemyTypes.DISCORD:
                    anim.SetLayerWeight(2, 1.0f);
                break;

                case EnemyTypes.CHANGELING:
                    anim.SetLayerWeight(3, 1.0f);
                break;
            }
        }
    }

    // Esta función se ejecuta cada X tiempo
    public void FixedUpdate() {
        Vector2 raycastOrigin = new Vector2(gameObject.transform.position.x, transform.position.y);

        RaycastHit2D hit;

        if(vertical) {
            if (rightMotion) {
                hit = Physics2D.Raycast(raycastOrigin, Vector2.up, rayLength, groundLayer);
            }
            else {
                hit = Physics2D.Raycast(raycastOrigin, Vector2.down, rayLength, groundLayer);
            }

            if(hit)
                rightMotion = !rightMotion;

            // Si la posición original del enemigo sumada a la distancia máxima
            // es inferior a la posición actual el enemigo sigue moviéndose a la derecha.
            if ((transform.position.y < (originalPosition.y + distance)) && rightMotion) {
                rb.linearVelocity = new Vector2(rb.linearVelocityX, speed);
            }
            else if ((transform.position.y >= (originalPosition.y + distance)) && rightMotion) rightMotion = false;
            // Si la posición original del enemigo restándole la distancia máxima
            // es inferior a la posición actual el enemigo sigue moviéndose a la izquierda.
            if ((transform.position.y > (originalPosition.y - distance)) && !rightMotion) {
                rb.linearVelocity = new Vector2(rb.linearVelocityX, -speed);
            }
            else if ((transform.position.y <= (originalPosition.y - distance)) && !rightMotion) rightMotion = true;

        } else {
            if (rightMotion) {
                hit = Physics2D.Raycast(raycastOrigin, Vector2.right, rayLength, groundLayer);
            }
            else {
                hit = Physics2D.Raycast(raycastOrigin, Vector2.left, rayLength, groundLayer);
            }

            if(hit)
                rightMotion = !rightMotion;

            // Si la posición original del enemigo sumada a la distancia máxima
            // es inferior a la posición actual el enemigo sigue moviéndose a la derecha.
            if ((transform.position.x < (originalPosition.x + distance)) && rightMotion) {
                rb.linearVelocity = new Vector2(speed, rb.linearVelocityY);
            }
            else if ((transform.position.x >= (originalPosition.x + distance)) && rightMotion) rightMotion = false;
            // Si la posición original del enemigo restándole la distancia máxima
            // es inferior a la posición actual el enemigo sigue moviéndose a la izquierda.
            if ((transform.position.x > (originalPosition.x - distance)) && !rightMotion) {
                rb.linearVelocity = new Vector2(-speed, rb.linearVelocityY);
            }
            else if ((transform.position.x <= (originalPosition.x - distance)) && !rightMotion) rightMotion = true;

            GetComponent<SpriteRenderer>().flipX = rightMotion;
        }
    }

    private void OnCollisionEnter2D(Collision2D other) {
        if (other.gameObject.tag == "Player" && !stomped) {
            if(!other.transform.GetComponent<PlayerController>().enabled) {
                return;
            }

            Vector2 playerPos = other.transform.position;

            Debug.Log($"{playerPos.y} vs {transform.position.y}");
            Debug.Log($"Also {playerPos.y} vs {transform.position.y + heightOffset}");

            if (playerPos.y <= transform.position.y + heightOffset && !other.transform.GetComponent<PlayerController>().hasStarPower) {
                Debug.Log("Dead");
                if (TryGetComponent<BoxCollider2D>(out BoxCollider2D collider)) {
                    collider.isTrigger = true;
                    rb.constraints = RigidbodyConstraints2D.FreezeAll;
                } else if (TryGetComponent<CompositeCollider2D>(out CompositeCollider2D comCollider)) {
                    comCollider.isTrigger = true;
                }
                if (TryGetComponent<Animator>(out Animator anim)) {
                    anim.SetTrigger("killed");
                }
                if(AudioManager.Instance != null)
                    AudioManager.Instance.PlayEffect("PlayerHit", false);

                rightMotion = !rightMotion; 
                other.gameObject.tag = "Untagged";
                other.transform.GetComponent<PlayerController>().Die();
                SCManager.Instance.LoadScene("GameOver", 5.0f);
            } else {
                Debug.Log("I die");
                if (TryGetComponent<Animator>(out Animator anim)) {
                    anim.SetTrigger("stomped");
                }

                if(deadSound != null && AudioManager.Instance != null)
                    AudioManager.Instance.PlayEffect(deadSound, false);


                rb.constraints = RigidbodyConstraints2D.FreezeAll;
                speed = 0;
                stomped = true;
                if (TryGetComponent<BoxCollider2D>(out BoxCollider2D collider)) {
                    collider.isTrigger = true;
                    rb.constraints = RigidbodyConstraints2D.FreezeAll;
                    Destroy(gameObject, 1.5f);
                } 
            }
        }
    }
}
