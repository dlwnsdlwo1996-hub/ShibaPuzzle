using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Audio Sources")]
    public AudioSource bgmSource; // 배경음용 (Loop 체크 필수)
    private AudioSource sfxSource; // 효과음용

    [Header("Background Music Clips")]
    public AudioClip mainBgm;
    public AudioClip bossBgm;

    [Header("Sfx Clips")]
    public AudioClip successSfx;      // 같은 색 통과
    public AudioClip failureSfx;      // 다른 색 충돌
    public AudioClip shootSfx;        // 보스전 총소리
    public AudioClip itemUseSfx;      // 아이템 사용 (무적 시작)
    public AudioClip itemPickupSfx;   // 아이템 획득

    private AudioSource itemAudioSource; // 아이템 전용 (BGM 일시정지 대응용)
    private PlayerCollision player;

    private float lastGauge;
    private int lastHp;
    private bool isPlayingBossBgm = false;
    private bool wasInvincible = false;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); }

        sfxSource = gameObject.AddComponent<AudioSource>();
        // 아이템 소리가 길 수 있으므로 전용 소스 하나 더 추가
        itemAudioSource = gameObject.AddComponent<AudioSource>();
    }

    void Start()
    {
        player = Object.FindFirstObjectByType<PlayerCollision>();
        if (player != null) { lastGauge = player.gauge; lastHp = player.currentHp; }
        if (mainBgm != null) PlayBGM(mainBgm);
    }

    void Update()
    {
        if (player == null) { player = Object.FindFirstObjectByType<PlayerCollision>(); return; }

        HandleInvincibleMusic(); // 무적 아이템 관련 BGM 제어 로직

        // --- 1. 성공/실패 효과음 자동 감지 ---
        if (player.gauge > lastGauge) PlaySFX(successSfx);
        else if (player.currentHp < lastHp) PlaySFX(failureSfx);

        lastGauge = player.gauge;
        lastHp = player.currentHp;

        // --- 2. BGM 자동 전환 (무적 상태가 아닐 때만 작동) ---
        if (!player.isInvincible)
        {
            if (player.gauge >= 100f && !isPlayingBossBgm)
            {
                PlayBGM(bossBgm);
                isPlayingBossBgm = true;
            }
            else if (player.gauge <= 0f && isPlayingBossBgm)
            {
                PlayBGM(mainBgm);
                isPlayingBossBgm = false;
            }
        }

        // --- 3. 보스전 총소리 ---
        if (isPlayingBossBgm && !player.isInvincible && Input.GetKeyDown(KeyCode.Space)) PlaySFX(shootSfx);
    }

    // 아이템 사용 시 BGM을 멈추고 복구하는 핵심 로직
    private void HandleInvincibleMusic()
    {
        // 1. 아이템 사용 시작 시점
        if (player.isInvincible && !wasInvincible)
        {
            bgmSource.Pause(); // 기존 BGM 일시정지
            if (itemUseSfx != null) itemAudioSource.PlayOneShot(itemUseSfx);
        }

        // 2. 아이템 효과 종료 시점 (isInvincible이 false가 되는 순간)
        if (!player.isInvincible && wasInvincible)
        {
            bgmSource.UnPause(); // 멈췄던 BGM 다시 재생

            // 만약 무적 시간 동안 보스전에 돌입했거나 끝났을 경우를 대비해 BGM 다시 체크
            AudioClip correctBgm = (player.gauge >= 100f) ? bossBgm : mainBgm;
            if (bgmSource.clip != correctBgm) PlayBGM(correctBgm);
        }

        wasInvincible = player.isInvincible;
    }

    public void PlayBGM(AudioClip clip)
    {
        if (clip == null || bgmSource == null) return;
        if (bgmSource.clip == clip && bgmSource.isPlaying) return;

        bgmSource.Stop();
        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null) sfxSource.PlayOneShot(clip, 0.8f);
    }

    // 아이템 습득은 충돌 즉시 발생하므로 기존 방식 유지
    public void OnItemPickup() => PlaySFX(itemPickupSfx);
}