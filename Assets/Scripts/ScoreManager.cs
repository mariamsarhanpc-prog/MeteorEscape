
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    private float score;

    void Start()
    {
        if (scoreText == null)
        {
            scoreText = GetComponent<TextMeshProUGUI>() ?? GetComponentInChildren<TextMeshProUGUI>();
            if (scoreText == null)
            {
                Debug.LogError("ScoreManager: scoreText is not assigned on " + gameObject.name + ". Assign a TextMeshPro - Text (UI) in the Inspector.");
            }
            else
            {
                scoreText.text = "0";
            }
        }
        else
        {
            scoreText.text = "0";
        }
    }

    void Update()
    {
        if (GameObject.FindGameObjectWithTag("Player") != null)
        {
            score += Time.deltaTime;
            if (scoreText != null)
            {
                scoreText.text = ((int)score).ToString();
            }
        }
    }
}