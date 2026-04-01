using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[DefaultExecutionOrder(-1)]
[RequireComponent(typeof(Canvas))]
public class CanvasHelper : MonoBehaviour
{
    private static readonly List<CanvasHelper> helpers = new();

    public static UnityEvent OnResolutionOrOrientationChanged = new();

    private static bool screenChangeVarsInitialized;
    private static ScreenOrientation lastOrientation = ScreenOrientation.Portrait;
    private static Vector2 lastResolution = Vector2.zero;
    private static Rect lastSafeArea = Rect.zero;

    [SerializeField] private RectTransform outsideSafeAreaTransformTop;

    [SerializeField] private RectTransform outsideSafeAreaTransformBot;

    private Canvas canvas;
    private RectTransform safeAreaTransform;

    private void Awake()
    {
        if (!helpers.Contains(this))
            helpers.Add(this);

        canvas = GetComponent<Canvas>();

        safeAreaTransform = transform.Find("SafeArea") as RectTransform;

        if (!screenChangeVarsInitialized)
        {
            lastOrientation = Screen.orientation;
            lastResolution.x = Screen.width;
            lastResolution.y = Screen.height;
            lastSafeArea = Screen.safeArea;

            screenChangeVarsInitialized = true;
        }

        ApplySafeArea();
    }

    private void Update()
    {
        if (helpers[0] != this)
            return;

        if (Application.isMobilePlatform && Screen.orientation != lastOrientation)
            OrientationChanged();

        if (Screen.safeArea != lastSafeArea)
            SafeAreaChanged();

        if (Mathf.Abs(Screen.width - lastResolution.x) > 0.01f || Mathf.Abs(Screen.height - lastResolution.y) > 0.1f)
            ResolutionChanged();
    }

    private void OnDestroy()
    {
        if (helpers != null && helpers.Contains(this))
            helpers.Remove(this);
    }

    private void ApplySafeArea()
    {
        if (safeAreaTransform == null)
            return;

        var safeArea = Screen.safeArea;

        var anchorMin = safeArea.position;
        var anchorMax = safeArea.position + safeArea.size;
        anchorMin.x /= canvas.pixelRect.width;
        anchorMin.y /= canvas.pixelRect.height;
        anchorMax.x /= canvas.pixelRect.width;
        anchorMax.y /= canvas.pixelRect.height;

        safeAreaTransform.anchorMin = anchorMin;
        safeAreaTransform.anchorMax = anchorMax;

        if (outsideSafeAreaTransformTop != null)
            outsideSafeAreaTransformTop.anchorMin = new Vector2(0f, anchorMax.y);
        if (outsideSafeAreaTransformBot != null)
            outsideSafeAreaTransformBot.anchorMax = new Vector2(1f, anchorMin.y);
    }

    private static void OrientationChanged()
    {
        lastOrientation = Screen.orientation;
        lastResolution.x = Screen.width;
        lastResolution.y = Screen.height;

        OnResolutionOrOrientationChanged.Invoke();
    }

    private static void ResolutionChanged()
    {
        lastResolution.x = Screen.width;
        lastResolution.y = Screen.height;

        OnResolutionOrOrientationChanged.Invoke();
    }

    private static void SafeAreaChanged()
    {
        lastSafeArea = Screen.safeArea;

        foreach (var canvas in helpers)
            canvas.ApplySafeArea();
    }
}