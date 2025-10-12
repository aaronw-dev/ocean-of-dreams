using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager global;
    public TMP_Text scoreText;
    public TMP_Text gameEnd;
    [SerializeField] private int score;
    float lerpScore;
    private void Awake()
    {
        global = this;
    }
    void Update()
    {
        lerpScore = Mathf.Lerp(lerpScore, (float)score, Time.deltaTime * 5);
        scoreText.text = Mathf.RoundToInt(lerpScore).ToString() + " pts";
        gameEnd.text = $"You finished with {Mathf.CeilToInt(score)} points!";
    }
    public void AddScore(int _score)
    {
        score += _score;
    }
    public int GetScore()
    {
        return score;
    }
}
