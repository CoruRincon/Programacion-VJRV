using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] GameObject enemy;

    // Variables públicas
    public float timeBetweenGenerations = 1f;
    public float spawnLineLength = 2f;

    [SerializeField]
    private float minTimeBetweenGenerations;
    [SerializeField]
    private float spawnRateIncrease;


    [SerializeField]
    private float maxBugSpeedMultiplier;
    [SerializeField]
    private float bugSpeedincrease;


    [SerializeField]
    bool destroyOnLeave = false;

    private float currentSpeed = 1.0f;

    void Start() {
        StartCoroutine(GenerateEnemy());
    }

    IEnumerator GenerateEnemy() {

        // La corrutina estará siempre en ejecución
        while (true) {

            // Posición aleatoria de spawn a lo largo de la línea
            float randomPosY = Random.Range(transform.position.y - spawnLineLength, transform.position.y + spawnLineLength);

            // Instanciamos el nuevo enemigo en una posición vertical aleatoria
            GameObject newEnemy = Instantiate(enemy, new Vector2(transform.localPosition.x, randomPosY), Quaternion.identity);

            newEnemy.GetComponent<BugMotion>().SetSpeed(currentSpeed);
            newEnemy.GetComponent<BugMotion>().destroyOnLeave = destroyOnLeave;

            newEnemy.transform.SetParent(null); // Desvinculamos el enemigo del objeto padre

            // La corrutina se pausa durante el tiempo indicado
            // en la variable pública timeBetweenGenerations
            yield return new WaitForSeconds(timeBetweenGenerations);

        }
    }

    public void IncreaseSpawnRate() {
        if (timeBetweenGenerations > minTimeBetweenGenerations) {
            Mathf.Clamp(timeBetweenGenerations -= spawnRateIncrease, 0.0f, minTimeBetweenGenerations);
        } else { 
            timeBetweenGenerations = minTimeBetweenGenerations;
        }
    }

    public void IncreaseBugSpeed() {
        if (currentSpeed < maxBugSpeedMultiplier) {
            Mathf.Clamp(currentSpeed += bugSpeedincrease, 0.0f, maxBugSpeedMultiplier);
        }
    }


}
