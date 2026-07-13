using UnityEngine;

public class PipeMove : MonoBehaviour
{
    
    // Velocidad a la que la tuberia se mueve hacia la izquierda
    public float velocidad = 3f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // En cada frame movemos la tuberia un poco a la izquierda
        // Vector2.left significa hacia la izquierda (-x)
        // Time.deltaTime hace que el movimiento sea suave e igual en computadoras rapidas o lentas
        transform.position += (Vector3)Vector2.left * velocidad * Time.deltaTime;

        // Si la tuberia ya salio bien por la izquierda la destruimos, para no acumular basura en la memoria
        if (transform.position.x < -10f)
        {
            Destroy(gameObject);
        }
    }
}
