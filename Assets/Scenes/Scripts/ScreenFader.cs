using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance { get;   private set; }
    public CanvasGroup faderCanvasGroup;
    public float fadeDuration = 1f;//fade duration in seconds
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }else if (Instance!= this)
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);
        
    }
    //淡入场景
    public IEnumerator FadeSceneIn()
    {
        yield return StartCoroutine(FadeInOut(0f, faderCanvasGroup));
        faderCanvasGroup.gameObject.SetActive(false);//hide the fader canvas group
    }
    //淡出场景
    public IEnumerator FadeSceneOut()
    {
        faderCanvasGroup.gameObject.SetActive(true);//show the fader canvas group
        yield return StartCoroutine(FadeInOut(1f, faderCanvasGroup));

    }
    //淡入淡出场景具体实现
    public IEnumerator FadeInOut(float finalAlpha,CanvasGroup canvasGroup)
    {
        yield return canvasGroup.DOFade(finalAlpha, fadeDuration).WaitForCompletion();
    }
}
