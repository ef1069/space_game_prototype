using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ScoreKeeper : MonoBehaviour
{
    public Text scoreText;
    double score = 0.0f;
    public GameObject collectedPopup;
    void FixedUpdate()
    {
        UpdateDisplay();
    }

    public void ScorePoint()
    {
        score++;
    }

    private void UpdateDisplay()
    {
        scoreText.text = $"{score}/4";
    }  

}
