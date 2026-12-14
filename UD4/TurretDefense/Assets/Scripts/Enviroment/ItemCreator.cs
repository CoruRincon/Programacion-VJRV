using UnityEngine;

public class ItemCreator : MonoBehaviour {

    // Referencias privadas accesibles desde el inspector
    [SerializeField] GameObject[] itemPrefabs; // Vector con los prefabs de los ítems

    // Variables públicas
    public float probability = 0.15f;

    public float lifeTime = 5f;

    public void ItemGenerator(Transform dropPosition) {

        // Seleccionamos una de las posiciones del vector al azar
        int options = itemPrefabs.Length;
        int randomOption = Random.Range(0, options);

        // Calculamos la probabilidad generando un
        // un número aleatorio entre 0 y 1
        float randomProbability = Random.Range(0f, 1f);

        // Si la probabilidad se cumple se genera el ítem aleatorio
        if (randomProbability <= probability) {
            // Instanciamos un objeto aleatorio de la lista
            GameObject newItem = Instantiate(itemPrefabs[randomOption], dropPosition);

            // Cambiamos la capa del objeto que se acaba de instanciar
            newItem.layer = LayerMask.NameToLayer("DroppedItems");

            // Ignoramos la colisión entre objetos de las capas por defecto
            // (o la que hayas configurado para los enemigos) y DroppedItems
            Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer("DroppedItems"), LayerMask.NameToLayer("Default"));

            // Lo desvinculamos del objeto padre
            newItem.transform.SetParent(null);

            Destroy(newItem, lifeTime);
        }
    }

}

