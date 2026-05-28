using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public UnityEvent CustomEvent;
    public float holdInterval = 0.2f;  
    private bool isHolding = false;
    private float timer = 0f;

    void Update()
    {
        if (isHolding)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                CustomEvent?.Invoke();
                timer = holdInterval;
            }
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isHolding = true;
        timer = 0f; // gọi ngay lần đầu tiên khi nhấn giữ
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isHolding = false;
    }
}
