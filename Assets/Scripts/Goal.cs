using UnityEngine;
using TMPro;

public class ScoreObj : MonoBehaviour
{
    [Header("Score")]
    public TextMeshProUGUI score;
    private int scoreValue = 0;



    private void Start()
    {
        UpdateScoreUI();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            // Increase score
            scoreValue++;

            // Update UI
            UpdateScoreUI();

          
        }
    }

    private void UpdateScoreUI()
    {
        if (score != null)
        {
            score.text = "Score: " + scoreValue;
        }
    }
}

//hello git whatsup?uu