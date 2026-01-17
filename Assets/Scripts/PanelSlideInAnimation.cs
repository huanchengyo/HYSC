using UnityEngine;
using System.Collections;

public class PanelSlideInAnimation : MonoBehaviour
{
    [Header("Animation Settings")]
    public float animationDuration = 2.0f;
    public float startYPosition = -200f;
    public float targetYPosition = 50f;
    
    private RectTransform rectTransform;
    private Vector2 startPosition;
    private Vector2 targetPosition;
    
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        StartCoroutine(SlideIn());
    }
    
    IEnumerator SlideIn()
    {
        // 设置初始位置
        startPosition = new Vector2(rectTransform.anchoredPosition.x, startYPosition);
        targetPosition = new Vector2(rectTransform.anchoredPosition.x, targetYPosition);
        
        rectTransform.anchoredPosition = startPosition;
        
        float elapsedTime = 0f;
        
        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / animationDuration;
            // 使用EaseOut缓动
            t = 1f - Mathf.Pow(1f - t, 3f);
            
            rectTransform.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, t);
            yield return null;
        }
        
        rectTransform.anchoredPosition = targetPosition;
    }
}

