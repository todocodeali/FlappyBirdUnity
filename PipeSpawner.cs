using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    
    // Arrastramos aqui el prefab de la tuberia desde el inspector
    public GameObject pipePrefab;

    // Cada cuantos segundos apararece una tuberia nueva
    public float intervalo = 2f;

    // Cuanto puede variar la altura del hueco (arriba/abajo)
    public float variacionAltura = 2f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // InvokeRepeating llama al metodo crearTuberia una y otra vez
        // empieza tras 1 segundo y repite cada intervalo de segundos
        InvokeRepeating("CrearTuberia", 1f, intervalo);
    }

    void CrearTuberia()
    {
        // Elegimos la altura aleatoria para el hueco
        float alturaAleatoria = Random.Range(-variacionAltura, variacionAltura);

        // Posicion donde nace la tuberia: la del spawner, con la Y variada
        Vector3 posicion = new Vector3(transform.position.x, alturaAleatoria, 0f);

        // Instantiate "Estampa" una copia del prefab en esa posicion
        Instantiate(pipePrefab, posicion, Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
