using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class BirdControl : MonoBehaviour
{

    // Fuerza del salto. La puedes ajustar desde el inspector
    public float fuerzaSalto = 5f;

    // Aqui guardamos el componente de fisica del pajaro
    private Rigidbody2D rb;

    private bool muerto = false;

    // Start se ejecuta una vez al empezar el juego
    void Start()
    {
        // Buscamos el RigidBody2D que le pusimos al pajaro y lo guardamos
        rb = GetComponent<Rigidbody2D>();
    }

    // Update se ejecuta cada frame (decenas de veces por segundo)
    void Update()
    {   
        if (muerto) return;

        bool clickMouse = Mouse.current != null &&
                          Mouse.current.leftButton.wasPressedThisFrame;

        if (clickMouse)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
        }
    }

    // OnCollisionEnter2D se llama automaticamente cuando este objeto choca con otro que tenga collision
    void OnCollisionEnter2D(Collision2D otro)
    {
        // Si el pajaro toca cualquier cosa, se acaba la partida
        GameOver();    
    }

    void GameOver()
    {
        muerto = true;

        // Reinicia la escena actual: vuelve a empezar el juego
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
