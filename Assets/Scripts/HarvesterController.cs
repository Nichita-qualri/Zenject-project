using UnityEngine;

public class HarvesterController : MonoBehaviour
{
    [Header("Настройки")]
    public float baseMoveSpeed = 3f;
    public float baseCollectRadius = 0.5f;
    public float rotationSpeed = 10f;

    private float _moveSpeed;
    private float _collectRadius;
    private bool _hasArmor = false;
    private bool _armorUsed = false;
    private Vector3 _targetPosition;
    private bool _isMoving = false;
    private RhythmManager _rhythmManager;
    private SpiceMarker _targetMarker;
    private ParticleSystem[] _sandDusts;

    void Start()
    {
        _targetPosition = transform.position;
        _rhythmManager = FindObjectOfType<RhythmManager>();
        _sandDusts = GetComponentsInChildren<ParticleSystem>();
        foreach (var dust in _sandDusts) dust.Stop();
        ApplyUpgrades();
    }

    void ApplyUpgrades()
    {
        int speedLevel = UpgradeManager.Instance != null ? UpgradeManager.Instance.GetSpeedLevel() : 0;
        int radiusLevel = UpgradeManager.Instance != null ? UpgradeManager.Instance.GetRadiusLevel() : 0;
        int armorLevel = UpgradeManager.Instance != null ? UpgradeManager.Instance.GetArmorLevel() : 0;

        _moveSpeed = baseMoveSpeed + speedLevel * 0.5f;
        _collectRadius = baseCollectRadius + radiusLevel * 0.2f;
        _hasArmor = armorLevel > 0;

        int skinIndex = PlayerPrefs.GetInt("SelectedSkin", 0);
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Color[] skinColors = {
                new Color(1f, 1f, 1f),           // базовый — белый
                new Color(0.10f, 0.23f, 0.42f),  // Атрейдес — синий
                new Color(0.42f, 0.10f, 0.10f),  // Харконнен — красный
                new Color(0.23f, 0.16f, 0.06f)   // Фримен — коричневый
            };
            if (skinIndex < skinColors.Length)
                sr.color = skinColors[skinIndex];
        }
    }

    void Update()
    {
        if (_isMoving)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                _targetPosition,
                _moveSpeed * Time.deltaTime
            );

            Vector3 direction = _targetPosition - transform.position;
            if (direction != Vector3.zero)
            {
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 90f;
                Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle);
                transform.rotation = Quaternion.Lerp(
                    transform.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime
                );
            }

            foreach (var dust in _sandDusts)
                if (!dust.isPlaying) dust.Play();

            if (Vector3.Distance(transform.position, _targetPosition) < 0.05f)
            {
                transform.position = _targetPosition;
                _isMoving = false;

                if (_targetMarker != null)
                {
                    _targetMarker.Collect();
                    _targetMarker = null;
                }
            }
        }
        else
        {
            foreach (var dust in _sandDusts)
                if (dust.isPlaying) dust.Stop();
        }
    }

    public void TapOnMarker(Vector3 markerPosition, SpiceMarker marker)
    {
        _targetPosition = new Vector3(markerPosition.x, markerPosition.y, transform.position.z);
        _targetMarker = marker;
        _isMoving = true;
    }

    public void DodgeTo(Vector3 position)
    {
        _targetPosition = position;
        _isMoving = true;
    }

    public bool TryUseArmor()
    {
        if (_hasArmor && !_armorUsed)
        {
            _armorUsed = true;
            Debug.Log("Броня использована!");
            return true;
        }
        return false;
    }

    public float GetCollectRadius() => _collectRadius;
}