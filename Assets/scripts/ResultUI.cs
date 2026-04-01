using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ResultUI : MonoBehaviour
{
    public TMP_Text timeText;
    public TMP_Text bugText;
    public TMP_Text scoreText;

    void Start()
    {
        timeText.text = $"TIME : {GameManager.LastClearTime:F1}s";
        bugText.text  = $"BUG  : {GameManager.LastBugCount}";
        scoreText.text = $"SCORE: {GameManager.LastScore}";
    }

    public void ToTitle()
    {
        SceneManager.LoadScene("Start Scene");
    }
}