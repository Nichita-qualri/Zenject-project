using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WormController : MonoBehaviour
{
    [Header("Настройки")]
    public float normalSpeed = 0f;
    public float angrySpeed = 0.3f;
    public float dangerDistance = 2f;
    public float deathDistance = 0.8f;

    [Header("UI")]
    public Image dangerOverlay;
    public TextMeshProUGUI dodgeText;

    private Transform _harvester;
    private float _currentSpeed = 0f;
    private RhythmManager _rhythmManager;
    private bool _inDanger = false;
    private bool _isDead = false;

    void Start()
    {
        _harvester = FindObjectOfType<HarvesterController>().transform;
        _rhythmManager = FindObjectOfType<RhythmManager>();
        _rhythmManager.onGoodTap.AddListener(OnGoodTap);
        _rhythmManager.onBadTap.AddListener(OnBadTap);

        if (dodgeText) dodgeText.alpha = 0f;
        if (dangerOverlay) dangerOverlay.color = new Color(1, 0, 0, 0);
    }

    void Update()
    {
        if (_harvester == null || _isDead) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            _harvester.position,
            _currentSpeed * Time.deltaTime
        );

        float dist = Vector3.Distance(transform.position, _harvester.position);
        _inDanger = dist <= dangerDistance;

        if (dist <= deathDistance)
        {
            PlayerDied();
            return;
        }

        if (dangerOverlay != null)
        {
            float alpha = _inDanger ? 0.3f : 0f;
            Color c = dangerOverlay.color;
            dangerOverlay.color = new Color(c.r, c.g, c.b,
                Mathf.Lerp(c.a, alpha, Time.deltaTime * 5f));
        }

        if (dodgeText != null)
        {
            dodgeText.alpha = _inDanger ?
                Mathf.Lerp(dodgeText.alpha, 1f, Time.deltaTime * 5f) :
                Mathf.Lerp(dodgeText.alpha, 0f, Time.deltaTime * 5f);
        }
    }

    void PlayerDied()
    {
        HarvesterController harvester = FindObjectOfType<HarvesterController>();
        if (harvester != null && harvester.TryUseArmor())
        {
            // Броня спасла — отбрасываем червя
            ResetWorm(harvester.transform.position + Vector3.down * 4f);
            return;
        }

        _isDead = true;
        _currentSpeed = 0f;

        if (GameManager.Instance != null)
            GameManager.Instance.GameOver();

        if (dangerOverlay != null)
            dangerOverlay.color = new Color(1, 0, 0, 0.6f);

        if (dodgeText != null)
        {
            dodgeText.text = "YOU DIED";
            dodgeText.alpha = 1f;
        }

        Invoke(nameof(ShowDeath), 1.5f);
    }

    void ShowDeath()
    {
        int score = GameManager.Instance != null ? GameManager.Instance.GetSpice() : 0;
        DeathScreen.Instance?.ShowDeathScreen(score);
    }

    void RestartScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }

    void OnGoodTap()
    {
        _currentSpeed = normalSpeed;
    }

    void OnBadTap()
    {
        _currentSpeed = angrySpeed;
    }

    public void ResetWorm(Vector3 spawnPosition)
    {
        transform.position = spawnPosition;
        _currentSpeed = 0f;
    }

    public void StopWorm()
    {
        _isDead = true;
        _currentSpeed = 0f;
    }
}