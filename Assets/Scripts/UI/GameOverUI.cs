using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    public static GameOverUI Instance { get; private set; }

    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI finalScoreText;

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public void Show(int score)
    {
        finalScoreText.text = "Score: " + score;
        panel.SetActive(true);
        Time.timeScale = 0f;   // หยุดเกม
    }

    public void Restart()
    {
        Time.timeScale = 1f;   // ต้องคืนค่าก่อนโหลด Scene ไม่งั้นเกมค้าง
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}