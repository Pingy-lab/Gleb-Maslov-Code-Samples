using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MoneyFlyUI : MonoBehaviour
{
    [Header("Links")]
    [SerializeField] private Canvas canvas;
    [SerializeField] private Camera worldCamera;
    [SerializeField] private RectTransform targetIcon; // иконка денег на Canvas
    [SerializeField] private Image flyingMoneyPrefab; // prefab UI Image с купюрой

    [Header("Fly Settings")]
    [SerializeField] private float flyDuration = 0.55f;
    [SerializeField] private float arcHeight = 120f;
    [SerializeField] private float startScale = 0.7f;
    [SerializeField] private float endScale = 0.35f;

    [Header("Target Pulse")]
    [SerializeField] private float pulseScale = 1.25f;
    [SerializeField] private float pulseDuration = 0.18f;

    private RectTransform canvasRect;
    private Vector3 targetBaseScale;
    private Coroutine pulseRoutine;

    private void Awake()
    {
        if (canvas == null)
            canvas = GetComponentInParent<Canvas>();

        canvasRect = canvas.transform as RectTransform;

        if (worldCamera == null)
            worldCamera = Camera.main;

        if (targetIcon != null)
            targetBaseScale = targetIcon.localScale;
    }

    public void FlyFromWorld(Vector3 worldPosition, Sprite spriteOverride = null, Action onArrive = null)
    {
        if (canvas == null || targetIcon == null || flyingMoneyPrefab == null)
        {
            onArrive?.Invoke();
            return;
        }

        Image flyingImage = Instantiate(flyingMoneyPrefab, canvas.transform);
        flyingImage.raycastTarget = false;

        if (spriteOverride != null)
            flyingImage.sprite = spriteOverride;

        RectTransform flyRect = flyingImage.rectTransform;

        Vector2 startPos = WorldToCanvasPosition(worldPosition);
        Vector2 endPos = UIToCanvasPosition(targetIcon);

        flyRect.anchoredPosition = startPos;
        flyRect.localScale = Vector3.one * startScale;

        StartCoroutine(FlyRoutine(flyRect, flyingImage, startPos, endPos, onArrive));
    }

    private IEnumerator FlyRoutine(
        RectTransform flyRect,
        Image image,
        Vector2 startPos,
        Vector2 endPos,
        Action onArrive)
    {
        float timer = 0f;

        while (timer < flyDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / flyDuration);

            float smoothT = EaseOutCubic(t);

            Vector2 pos = Vector2.Lerp(startPos, endPos, smoothT);

            // Дуга / амплитуда полёта
            pos.y += Mathf.Sin(t * Mathf.PI) * arcHeight;

            flyRect.anchoredPosition = pos;

            float scale = Mathf.Lerp(startScale, endScale, smoothT);
            flyRect.localScale = Vector3.one * scale;

            if (image != null)
            {
                Color c = image.color;
                c.a = Mathf.Lerp(1f, 0.65f, smoothT);
                image.color = c;
            }

            yield return null;
        }

        Destroy(flyRect.gameObject);

        onArrive?.Invoke();

        PlayTargetPulse();
    }

    private void PlayTargetPulse()
    {
        if (targetIcon == null) return;

        if (pulseRoutine != null)
            StopCoroutine(pulseRoutine);

        pulseRoutine = StartCoroutine(PulseRoutine());
    }

    private IEnumerator PulseRoutine()
    {
        float halfDuration = pulseDuration / 2f;

        float timer = 0f;
        while (timer < halfDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / halfDuration);

            targetIcon.localScale = Vector3.Lerp(
                targetBaseScale,
                targetBaseScale * pulseScale,
                EaseOutCubic(t)
            );

            yield return null;
        }

        timer = 0f;
        while (timer < halfDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / halfDuration);

            targetIcon.localScale = Vector3.Lerp(
                targetBaseScale * pulseScale,
                targetBaseScale,
                EaseOutCubic(t)
            );

            yield return null;
        }

        targetIcon.localScale = targetBaseScale;
        pulseRoutine = null;
    }

    private Vector2 WorldToCanvasPosition(Vector3 worldPosition)
    {
        Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(worldCamera, worldPosition);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPoint,
            GetCanvasCamera(),
            out Vector2 localPoint
        );

        return localPoint;
    }

    private Vector2 UIToCanvasPosition(RectTransform uiElement)
    {
        Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(GetCanvasCamera(), uiElement.position);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPoint,
            GetCanvasCamera(),
            out Vector2 localPoint
        );

        return localPoint;
    }

    private Camera GetCanvasCamera()
    {
        if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            return null;

        if (canvas.worldCamera != null)
            return canvas.worldCamera;

        return Camera.main;
    }

    private float EaseOutCubic(float t)
    {
        return 1f - Mathf.Pow(1f - t, 3f);
    }
}