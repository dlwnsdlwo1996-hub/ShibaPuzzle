using UnityEngine;
using System.Collections;

public class BossManager : MonoBehaviour
{
    public static BossManager Instance;

    [Header("보스 설정")]
    public GameObject bossObject;
    public GameObject warningImage;

    [Header("보스 연출")]
    public Vector3 bossPosition = new Vector3(7f, 0f, 0f);
    public float maxScale = 3.5f;
    public float growSpeed = 1.5f;
    public float shakeIntensity = 0.15f;

    [Header("전투 시스템")]
    public GameObject energyBlastPrefab;
    public float gaugeDrainSpeed = 15f;

    private bool isBossPhase = false;
    private PlayerCollision player;
    private Vector3 initialPos;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        player = Object.FindFirstObjectByType<PlayerCollision>();
        if (bossObject != null)
        {
            bossObject.SetActive(false);
            bossObject.transform.position = bossPosition;
            bossObject.transform.localScale = Vector3.zero;
            initialPos = bossPosition;
        }
        if (warningImage != null) warningImage.SetActive(false);
    }

    public bool IsBossActive() => isBossPhase;

    public void StartBossRaid()
    {
        if (isBossPhase) return;
        StartCoroutine(BossEntranceSequence());
    }

    IEnumerator BossEntranceSequence()
    {
        isBossPhase = true;
        if (warningImage != null)
        {
            for (int i = 0; i < 3; i++)
            {
                warningImage.SetActive(true);
                yield return new WaitForSecondsRealtime(0.3f);
                warningImage.SetActive(false);
                yield return new WaitForSecondsRealtime(0.3f);
            }
        }

        if (bossObject != null)
        {
            bossObject.SetActive(true);
            float currentScale = 0f;
            while (currentScale < maxScale)
            {
                currentScale += Time.deltaTime * growSpeed;
                bossObject.transform.localScale = Vector3.one * currentScale;
                yield return null;
            }
            bossObject.transform.localScale = Vector3.one * maxScale;
        }
        StartCoroutine(BossBattleLoop());
    }

    IEnumerator BossBattleLoop()
    {
        while (player != null && player.gauge > 0)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                // [수정 핵심] 점수를 올리고 UI에 즉시 반영
                player.score += 100;
                if (player.scoreText != null)
                    player.scoreText.text = player.score.ToString();

                SpawnEnergyBlast();
                StartCoroutine(ShakeBoss());
            }

            player.gauge -= Time.deltaTime * gaugeDrainSpeed;
            yield return null;
        }
        yield return StartCoroutine(EndBossSequence());
    }

    IEnumerator ShakeBoss()
    {
        if (bossObject == null) yield break;
        float elapsed = 0f;
        while (elapsed < 0.1f)
        {
            bossObject.transform.position = initialPos + (Vector3)Random.insideUnitCircle * shakeIntensity;
            elapsed += Time.deltaTime;
            yield return null;
        }
        bossObject.transform.position = initialPos;
    }

    IEnumerator EndBossSequence()
    {
        if (bossObject != null)
        {
            float currentScale = maxScale;
            while (currentScale > 0)
            {
                currentScale -= Time.deltaTime * growSpeed * 2f;
                bossObject.transform.localScale = Vector3.one * Mathf.Max(currentScale, 0);
                yield return null;
            }
            bossObject.SetActive(false);
        }
        isBossPhase = false;
    }

    void SpawnEnergyBlast()
    {
        if (energyBlastPrefab != null && player != null)
        {
            Instantiate(energyBlastPrefab, player.transform.position, Quaternion.identity);
        }
    }
}