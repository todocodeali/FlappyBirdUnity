 using UnityEngine;

public class ScoreZone : MonoBehaviour
{
    bool contado = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!contado && other.CompareTag("Player"))
        {
            contado = true;
            FindObjectOfType<ScoreManager>().SumarPunto();
        }
    }
}