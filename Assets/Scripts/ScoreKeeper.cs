using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ScoreKeeper : MonoBehaviour
{
    public Text scoreText;
    public double score = 0.0f;
    public GameObject collectedPopup;
    void FixedUpdate()
    {
        UpdateDisplay();
    }

    public void ScorePoint()
    {
        score++;
        if (score == 4)
        {
            FindAnyObjectByType<GameOverScript>().ShowMenu();
        }
    }

    private void UpdateDisplay()
    {
        scoreText.text = $"{score}/4";
    }
}
