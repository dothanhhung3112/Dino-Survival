using UnityEngine;
using System.Collections.Generic;

public static class LayoutUtility
{
    public struct Padding
    {
        public float left, right, top, bottom;

        public Padding(float all)
        {
            left = right = top = bottom = all;
        }

        public Padding(float horizontal, float vertical)
        {
            left = right = horizontal;
            top = bottom = vertical;
        }

        public Padding(float left, float right, float top, float bottom)
        {
            this.left = left;
            this.right = right;
            this.top = top;
            this.bottom = bottom;
        }
    }
    
    public static List<T> CreateVerticalLayout<T>(
        RectTransform parent,
        T prefab,
        int count,
        float spacing = 10f,
        Padding padding = default,
        System.Action<T, int> onSetup = null
    ) where T : Component
    {
        List<T> elements = new List<T>();
        float currentY = -padding.top;
        float contentWidth = parent.sizeDelta.x - padding.left - padding.right;

        for (int i = 0; i < count; i++)
        {
            T element = Object.Instantiate(prefab, parent);
            element.gameObject.SetActive(true);

            RectTransform rect = element.GetComponent<RectTransform>();
            if (rect == null) continue;

            rect.anchoredPosition = new Vector2(padding.left, currentY);
            currentY -= rect.sizeDelta.y + spacing;

            elements.Add(element);
            onSetup?.Invoke(element, i);
        }

        float totalHeight = Mathf.Abs(currentY) + padding.bottom;
        parent.sizeDelta = new Vector2(contentWidth + padding.left + padding.right, totalHeight);
        prefab.gameObject.SetActive(false);

        return elements;
    }
    
    public static List<T> CreateHorizontalLayout<T>(
        RectTransform parent,
        T prefab,
        int count,
        float spacing = 10f,
        Padding padding = default,
        System.Action<T, int> onSetup = null
    ) where T : Component
    {
        List<T> elements = new List<T>();
        float currentX = padding.left;
        float contentHeight = parent.sizeDelta.y - padding.top - padding.bottom;

        for (int i = 0; i < count; i++)
        {
            T element = Object.Instantiate(prefab, parent);
            element.gameObject.SetActive(true);

            RectTransform rect = element.GetComponent<RectTransform>();
            if (rect == null) continue;

            rect.anchoredPosition = new Vector2(currentX, -padding.top);
            currentX += rect.sizeDelta.x + spacing;

            elements.Add(element);
            onSetup?.Invoke(element, i);
        }

        float totalWidth = currentX + padding.right - spacing;
        parent.sizeDelta = new Vector2(totalWidth, contentHeight + padding.top + padding.bottom);
        prefab.gameObject.SetActive(false);

        return elements;
    }
}
