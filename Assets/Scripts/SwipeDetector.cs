using UnityEngine;

public class SwipeDetector : MonoBehaviour
{
    [Header("Настройки")]
    public float minSwipeDistance = 50f;
    public HarvesterController harvester;
    public WormController worm;

    private Vector2 _startTouch;
    private bool _swiping = false;

    void Update()
    {
        // Мышь для теста в редакторе
        if (Input.GetMouseButtonDown(0))
        {
            _startTouch = Input.mousePosition;
            _swiping = true;
        }

        if (Input.GetMouseButtonUp(0) && _swiping)
        {
            Vector2 delta = (Vector2)Input.mousePosition - _startTouch;

            if (Mathf.Abs(delta.x) > minSwipeDistance)
            {
                if (delta.x > 0)
                    DoSwipe(Vector3.right);
                else
                    DoSwipe(Vector3.left);
            }

            _swiping = false;
        }
    }

    void DoSwipe(Vector3 direction)
    {
        Debug.Log("Свайп: " + direction);
        Vector3 newPos = harvester.transform.position + direction * 3f;
        newPos.x = Mathf.Clamp(newPos.x, -4f, 4f);
        harvester.DodgeTo(newPos);

        // Отбрасываем червя назад
        Vector3 wormResetPos = harvester.transform.position + Vector3.down * 4f;
        worm.ResetWorm(wormResetPos);
    }
}