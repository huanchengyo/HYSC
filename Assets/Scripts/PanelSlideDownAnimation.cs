using UnityEngine;
using System.Collections;

public class PanelSlideDownAnimation : MonoBehaviour
{
    [Header("Animation Settings")]
    public float animationDuration = 0.5f;
    public float startYPosition = 200f;  // 屏幕上方外部
    public float targetYPosition = -50f;  // 屏幕内目标位置
    
    private RectTransform rectTransform;
    private Vector2 hiddenPosition;
    private Vector2 visiblePosition;
    private bool isVisible = false;
    private Coroutine currentAnimation;
    
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        hiddenPosition = new Vector2(rectTransform.anchoredPosition.x, startYPosition);
        visiblePosition = new Vector2(rectTransform.anchoredPosition.x, targetYPosition);
        rectTransform.anchoredPosition = hiddenPosition; // 初始隐藏
    }
    
    public void Show()
    {
        if (!isVisible)
        {
            if (currentAnimation != null)
            {
                StopCoroutine(currentAnimation);
            }
            currentAnimation = StartCoroutine(SlideDown());
            isVisible = true;
        }
    }
    
    public void Hide()
    {
        if (isVisible)
        {
            if (currentAnimation != null)
            {
                StopCoroutine(currentAnimation);
            }
            currentAnimation = StartCoroutine(SlideUp());
            isVisible = false;
        }
    }
    
    public bool IsVisible()
    {
        return isVisible;
    }
    
    IEnumerator SlideDown()
    {
        Vector2 startPos = rectTransform.anchoredPosition;
        Vector2 endPos = visiblePosition;
        
        float elapsedTime = 0f;
        
        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / animationDuration;
            // 使用EaseOut缓动
            t = 1f - Mathf.Pow(1f - t, 3f);
            
            rectTransform.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
            yield return null;
        }
        
        rectTransform.anchoredPosition = endPos;
        currentAnimation = null;
    }
    
    IEnumerator SlideUp()
    {
        Vector2 startPos = rectTransform.anchoredPosition;
        Vector2 endPos = hiddenPosition;
        
        float elapsedTime = 0f;
        
        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / animationDuration;
            // 使用EaseOut缓动
            t = 1f - Mathf.Pow(1f - t, 3f);
            
            rectTransform.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
            yield return null;
        }
        
        rectTransform.anchoredPosition = endPos;
        currentAnimation = null;
    }
}

