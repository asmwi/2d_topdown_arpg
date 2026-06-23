using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class MenuButtonAnim : MonoBehaviour
{
    [Header("Menu Buttons")]
    public Button[] menuButtons;
    
    [Header("Animation Settings")]
    public float slideInDuration = 0.5f;
    public float buttonDelay = 0.2f;
    public float slideDistance = 150f;
    public Ease slideInEase = Ease.OutBack;
    
    [Header("Hover Settings")]
    public float hoverScale = 1.1f;
    public float hoverDuration = 0.2f;
    
    private Vector2[] originalPositions;
    private bool hasStartedAnimation = false;
    private Dictionary<Button, bool> buttonHoverState = new Dictionary<Button, bool>();
    private void Awake()
    {
        StartCoroutine(ScreenFader.Instance.FadeSceneIn());
    }

    private void Start()
    {
        if (menuButtons == null || menuButtons.Length == 0)
        {
            Debug.LogWarning("MenuButtonAnim: No buttons assigned!");
            return;
        }
        
        StoreOriginalPositions();
        InitializeButtons();
        AddHoverComponents();
        StartCoroutine(WaitForFadeInAndSlide());
    }

    private void StoreOriginalPositions()
    {
        originalPositions = new Vector2[menuButtons.Length];
        for (int i = 0; i < menuButtons.Length; i++)
        {
            if (menuButtons[i] != null)
            {
                originalPositions[i] = menuButtons[i].GetComponent<RectTransform>().anchoredPosition;
            }
        }
    }

    private void InitializeButtons()
    {
        for (int i = 0; i < menuButtons.Length; i++)
        {
            if (menuButtons[i] != null)
            {
                RectTransform rect = menuButtons[i].GetComponent<RectTransform>();
                rect.anchoredPosition = new Vector2(originalPositions[i].x, originalPositions[i].y - slideDistance);
                buttonHoverState[menuButtons[i]] = false;
            }
        }
    }

    private void AddHoverComponents()
    {
        for (int i = 0; i < menuButtons.Length; i++)
        {
            if (menuButtons[i] != null)
            {
                ButtonHoverHandler hoverHandler = menuButtons[i].gameObject.GetComponent<ButtonHoverHandler>();
                if (hoverHandler == null)
                {
                    hoverHandler = menuButtons[i].gameObject.AddComponent<ButtonHoverHandler>();
                }
                hoverHandler.Initialize(hoverScale, hoverDuration);
            }
        }
    }

    private IEnumerator WaitForFadeInAndSlide()
    {
        yield return new WaitUntil(() => ScreenFader.Instance != null);
        yield return new WaitForSeconds(0.1f);
        yield return StartCoroutine(SlideButtonsIn());
    }

    private IEnumerator SlideButtonsIn()
    {
        if (hasStartedAnimation) yield break;
        hasStartedAnimation = true;

        for (int i = 0; i < menuButtons.Length; i++)
        {
            if (menuButtons[i] != null)
            {
                RectTransform rect = menuButtons[i].GetComponent<RectTransform>();
                rect.anchoredPosition = new Vector2(originalPositions[i].x, originalPositions[i].y - slideDistance);
                rect.DOAnchorPosY(originalPositions[i].y, slideInDuration).SetEase(slideInEase);
            }
            
            if (i < menuButtons.Length - 1)
            {
                yield return new WaitForSeconds(buttonDelay);
            }
        }
    }

    public void OnStartGameClicked()
    {
        SceneManager.LoadScene("level1");
    }

    public void OnQuitGameClicked()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}

public class ButtonHoverHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private float hoverScale = 1.1f;
    private float hoverDuration = 0.2f;
    private Tween currentTween;

    public void Initialize(float scale, float duration)
    {
        hoverScale = scale;
        hoverDuration = duration;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (currentTween != null)
        {
            currentTween.Kill();
        }
        currentTween = transform.DOScale(hoverScale, hoverDuration);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (currentTween != null)
        {
            currentTween.Kill();
        }
        currentTween = transform.DOScale(1f, hoverDuration);
    }
}
