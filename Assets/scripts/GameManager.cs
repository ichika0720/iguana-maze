using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public static float LastClearTime;
    public static int LastBugCount;
    public static int LastScore;

    [Header("UI")]
    public TMP_Text timeText;
    public ScoreSender scoreSender;
    public TMP_Text bugText;

    [Header("Goal Arrow")]
    public GameObject goalArrow;
    public Transform player;
    public Transform goal;

    private float startTime;
    private float clearTime;
    private bool isCleared = false;

    private int bugCount = 0;
    private bool arrowEnabled = false;
    private int CalculateScore()
    {
        int bugScore = bugCount * 100;
        int timePenalty = Mathf.FloorToInt(clearTime * 10f);

        return Mathf.Max(0, bugScore - timePenalty);
    }
    

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        startTime = Time.time;

        // ゴール矢印初期化
        if (goalArrow != null)
        {
            goalArrow.SetActive(false);

            GoalArrow arrow = goalArrow.GetComponent<GoalArrow>();
            if (arrow != null)
            {
                arrow.player = player;
                arrow.goal = goal;
            }
        }

        UpdateBugText();
    }

    void Update()
    {
        if (isCleared) return;

        float time = Time.time - startTime;
        UpdateTimeText(time);
    }

  
    // Bug 関連

    public void AddBug()
    {
        bugCount++;
        UpdateBugText();
    }

    // ゴール矢印関連

    public void EnableGoalArrow()
    {
        if (arrowEnabled) return;

        arrowEnabled = true;

        if (goalArrow != null)
            goalArrow.SetActive(true);
    }

    // ゴール到達
   
    public void OnGoal()
    {
        if (isCleared) return;

        isCleared = true;
        clearTime = Time.time - startTime;
        LastClearTime = clearTime;
        LastBugCount = bugCount;
        LastScore = CalculateScore();

        StartCoroutine(scoreSender.SendScore("とかげ", LastScore, LastClearTime, LastBugCount));
SceneManager.LoadScene("Result");
    }

    // UI 更新

    void UpdateTimeText(float time)
    {
        if (timeText != null)
            timeText.text = $"TIME: {time:F1}s";
    }

    void UpdateBugText()
    {
        if (bugText != null)
            bugText.text = $"BUG: {bugCount}";
    }
}