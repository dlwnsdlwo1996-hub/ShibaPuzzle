using UnityEngine;
using UnityEngine.UI; // Text 사용을 위해 필수
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Panels")]
    public GameObject startPanel;
    public GameObject gameOverPanel;
    public GameObject inGameUI;

    [Header("결과 화면 설정")]
    public Text finalScoreText; // 유니티 인스펙터에서 결과창 점수 텍스트를 꼭 연결하세요!

    private bool isGameOver = false;

    void Awake() { Instance = this; }

    void Start()
    {
        Time.timeScale = 0f;
        isGameOver = false;

        if (startPanel != null) startPanel.SetActive(true);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (inGameUI != null) inGameUI.SetActive(false);
    }

    void Update()
    {
        if (startPanel != null && startPanel.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Space)) OnClickStart();
        }

        if (isGameOver && gameOverPanel != null && gameOverPanel.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Space)) OnClickRestart();
        }
    }

    public void OnClickStart()
    {
        if (startPanel != null) startPanel.SetActive(false);
        if (inGameUI != null) inGameUI.SetActive(true);
        Time.timeScale = 1f;
    }

    // [중요 수정] 이제 score(인수 1개)를 정상적으로 전달받습니다.
    public void ShowGameOver(int score)
    {
        isGameOver = true;
        Time.timeScale = 0f; // 게임 정지

        if (inGameUI != null) inGameUI.SetActive(false);

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            // 최종 점수를 결과창 텍스트에 적용
            if (finalScoreText != null)
            {
                finalScoreText.text = score.ToString();
            }
        }
    }

    public void OnClickRestart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}