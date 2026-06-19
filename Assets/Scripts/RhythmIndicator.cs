using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class RhythmIndicator : MonoBehaviour
{
    [Header("Компоненты")]
    public RectTransform beatIndicator;
    public RhythmManager rhythmManager;
    public TextMeshProUGUI tapText;
    public Image beatImage;

    [Header("Настройки")]
    public float minScale = 0.5f;
    public float maxScale = 1.5f;

    [HideInInspector] public bool isInTapWindow = false;

    private float _timer;
    private float _beatInterval;

    void Start()
    {
        _beatInterval = 60f / rhythmManager.bpm;
        if (tapText) tapText.alpha = 0f;
    }

    void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= _beatInterval)
            _timer = 0f;

        float progress = _timer / _beatInterval;

        // Круг растёт от маленького к большому
        float scale = Mathf.Lerp(minScale, maxScale, progress);
        beatIndicator.localScale = Vector3.one * scale;

        // Окно тапа — последние 20% перед битом
        isInTapWindow = progress > 0.6f;

        // Цвет меняется — белый когда можно тапать
        if (beatImage != null)
        {
            if (isInTapWindow)
                beatImage.color = Color.white;
            else
                beatImage.color = new Color(0.94f, 0.75f, 0f); // золотой
        }

        // Вспышка TAP
        if (isInTapWindow)
        {
            if (tapText) tapText.alpha = 1f;
        }
        else
        {
            if (tapText) tapText.alpha = Mathf.Lerp(tapText.alpha, 0f, Time.deltaTime * 8f);
        }
    }
}