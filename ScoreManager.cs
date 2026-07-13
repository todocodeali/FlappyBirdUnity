 using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    private int score = 0;

    void Start()
    {
        ActualizarTexto();
    }

    public void SumarPunto()
    {
        score++;
        ActualizarTexto();
    }

    void ActualizarTexto()
    {
        scoreText.text = score.ToString();
    }
}