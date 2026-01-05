using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerCollision : MonoBehaviour
{
    public GameObject explosionPrefab;

    [Header("UI 연결")]
    public Image feverBarImage;
    public Text scoreText;
    public Text lifeText;
    public Text timerText;
    public Image itemIconImage;

    [Header("생존 및 게이지")]
    public int currentHp = 3;
    public int maxHp = 3;
    public float gauge = 0f;
    public float gaugePerWall = 10f;
    public int score = 0;

    [Header("무적 설정")]
    public bool hasItem = false;
    public bool isInvincible = false;
    public float invincibleDuration = 3.0f;
    private float invincibleTimer = 0f;
    private bool isSlowingDown = false;

    private SpriteRenderer spriteRenderer;
    private float playTime = 0f;
    private bool isGameOverState = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateUI();
        SetItemUI(false);
        if (feverBarImage != null) feverBarImage.fillAmount = 0;
    }

    void Update()
    {
        if (isGameOverState) return;

        playTime += Time.deltaTime;
        UpdateTimerUI();

        // 실시간 점수 및 게이지 반영
        if (scoreText != null) scoreText.text = score.ToString();
        if (feverBarImage != null) feverBarImage.fillAmount = gauge / 100f;

        if (Input.GetKeyDown(KeyCode.LeftControl) && hasItem && !isInvincible)
        {
            UseItem();
        }

        if (isInvincible) HandleInvincible();
    }

    void UseItem()
    {
        hasItem = false;
        SetItemUI(false);
        isInvincible = true;
        invincibleTimer = invincibleDuration;
        isSlowingDown = false;
        Time.timeScale = 1.8f;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("ItemBox"))
        {
            if (SoundManager.Instance != null) SoundManager.Instance.PlaySFX(SoundManager.Instance.itemPickupSfx);
            if (!hasItem) { hasItem = true; SetItemUI(true); }
            Destroy(other.gameObject);
            return;
        }

        PlayerMovement pm = GetComponent<PlayerMovement>();
        if (pm == null) return;

        if (other.CompareTag(pm.currentTag) || isInvincible || isSlowingDown)
        {
            ProcessSuccess(other, pm);
        }
        else if (!other.CompareTag("Untagged"))
        {
            ProcessFailure(other);
        }
    }

    void ProcessSuccess(Collider2D other, PlayerMovement pm)
    {
        SpawnExplosion(other);
        Destroy(other.gameObject);

        if (!isInvincible && !isSlowingDown)
        {
            gauge += gaugePerWall;
            score += 100;
            if (gauge >= 100f)
            {
                gauge = 100f;
                if (BossManager.Instance != null) BossManager.Instance.StartBossRaid();
            }
            pm.SetColor(Random.Range(0, pm.tagNames.Length));
        }
        else
        {
            score += 150;
        }
        UpdateUI();
    }

    void ProcessFailure(Collider2D other)
    {
        currentHp--;
        SpawnExplosion(other);
        Destroy(other.gameObject);
        if (currentHp <= 0)
        {
            currentHp = 0;
            isGameOverState = true;

            // [오류 해결] 수정된 GameManager의 입구(int)에 맞춰 score를 전달합니다.
            if (GameManager.Instance != null)
                GameManager.Instance.ShowGameOver(score);

            gameObject.SetActive(false);
        }
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (scoreText != null) scoreText.text = score.ToString();
        if (lifeText != null) lifeText.text = "Life: " + currentHp;
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            int min = Mathf.FloorToInt(playTime / 60F);
            int sec = Mathf.FloorToInt(playTime % 60F);
            timerText.text = string.Format("{0:00}:{1:00}", min, sec);
        }
    }

    void SetItemUI(bool active)
    {
        if (itemIconImage != null)
        {
            Color c = itemIconImage.color;
            c.a = active ? 1f : 0.2f;
            itemIconImage.color = c;
        }
    }

    void SpawnExplosion(Collider2D other)
    {
        if (explosionPrefab != null)
        {
            GameObject effect = Instantiate(explosionPrefab, other.transform.position, Quaternion.identity);
            var ps = effect.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                var main = ps.main;
                main.startColor = other.GetComponent<SpriteRenderer>().color;
            }
            Destroy(effect, 1f);
        }
    }

    void HandleInvincible()
    {
        invincibleTimer -= Time.unscaledDeltaTime;
        float hue = Mathf.PingPong(Time.time * 3f, 1f);
        spriteRenderer.color = Color.HSVToRGB(hue, 0.9f, 1f);
        if (invincibleTimer <= 0) StartCoroutine(SmoothStopInvincible());
    }

    IEnumerator SmoothStopInvincible()
    {
        isInvincible = false;
        isSlowingDown = true;
        spriteRenderer.color = Color.white;
        float elapsed = 0f;
        while (elapsed < 1.2f)
        {
            elapsed += Time.unscaledDeltaTime;
            Time.timeScale = Mathf.Lerp(0.4f, 1.0f, elapsed / 1.2f);
            Time.fixedDeltaTime = 0.02f * Time.timeScale;
            yield return null;
        }
        Time.timeScale = 1.0f;
        Time.fixedDeltaTime = 0.02f;
        isSlowingDown = false;
    }
}