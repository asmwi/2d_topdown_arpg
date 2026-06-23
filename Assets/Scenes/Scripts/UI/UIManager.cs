using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    [Header("UI组件")]
    public GameObject GameOverPanel;
    public GameObject GamePassPanel;
    public InventoryManager inventoryManager;
    public Button BtuRestart;
    public Button BtuNext;
    public Slider healthSlider;
    public Slider hpBufferSlider;
    public Slider dodgecoldSlider;
    public Slider mpSlider;
    public Slider mpBufferSlider;
    // 用于记录当前正在运行的缓冲协程
    private Coroutine mpBufferCoroutine;
    private Coroutine hpBufferCoroutine;
    protected virtual void Start()
    {
        BtuRestart.onClick.AddListener(OnRestartClick);
        BtuNext.onClick.AddListener(OnRestartClick);
    }
    private void Awake()
    {
        Instance = this;
    }

    //更新血量条
    public void updateHealthSlider(float maxvalue, float currentvalue)
    {
        if (healthSlider != null)
        {
            float oldValue = healthSlider.value;
            healthSlider.maxValue = maxvalue;
            healthSlider.value = currentvalue;
            // 蓝量增加时，缓冲条立即跟上
            if (currentvalue > oldValue)
            {
                if (hpBufferSlider != null)
                {
                    hpBufferSlider.maxValue = maxvalue;
                    hpBufferSlider.value = currentvalue;
                }
            }
            // 蓝量减少时，使用缓冲条动画
            else
            {
                // 【极其重要】如果上一次的缓冲动画还没播完，必须先强制停掉！
                if (hpBufferCoroutine != null)
                {
                    StopCoroutine(hpBufferCoroutine);
                }
                // 开启新的缓冲协程，并记录下来
                hpBufferCoroutine = StartCoroutine(UpdateBufferSlider(hpBufferSlider, currentvalue, maxvalue));
            }
        }

    }
    //冷却条
    public void DodgeColdSlider(float coldTime)
    {
        StartCoroutine(DodgeColdSliderCoroutine(coldTime));
    }
    //冷却条协程冷却条减少的过渡效果
    public IEnumerator DodgeColdSliderCoroutine(float coldTime)
    {
        dodgecoldSlider.maxValue = coldTime;
        dodgecoldSlider.value = coldTime;
        float elapseTime = 0;
        while (elapseTime < coldTime)
        {
            elapseTime += Time.deltaTime;
            dodgecoldSlider.value = elapseTime;
            yield return null;
        }
    }
    // 缓冲条动画协程
    private IEnumerator UpdateBufferSlider(Slider bufferSlider, float targetValue, float maxValue)
    {
        if (bufferSlider == null)
            yield break;

        bufferSlider.maxValue = maxValue;

        // 缓冲条逐渐接近目标值
        while (Mathf.Abs(bufferSlider.value - targetValue) > 0.01f)
        {
            bufferSlider.value = Mathf.Lerp(bufferSlider.value, targetValue, 5f * Time.deltaTime);
            yield return null;
        }

        bufferSlider.value = targetValue;
    }
    public void ShowGameOverPanel()
    {
        GameOverPanel.SetActive(true);
    }
    public void OnRestartClick()
    {
        //重新加载场景
        SceneManager.LoadScene("Menu");

    }
    public void ShowGamePassPanel()
    {
        GamePassPanel.SetActive(true);
    }
    //更新蓝条
    public void UpdateMPSlider(float maxvalue, float currentvalue)
    {

        if (mpSlider != null)
        {
            float oldValue = mpSlider.value;
            mpSlider.maxValue = maxvalue;
            mpSlider.value = currentvalue;
            // 蓝量增加时，缓冲条立即跟上
            if (currentvalue > oldValue)
            {
                if (mpBufferSlider != null)
                {
                    mpBufferSlider.maxValue = maxvalue;
                    mpBufferSlider.value = currentvalue;
                }
            }
            // 蓝量减少时，使用缓冲条动画
            else
            {
                // 【极其重要】如果上一次的缓冲动画还没播完，必须先强制停掉！
                if (mpBufferCoroutine != null)
                {
                    StopCoroutine(mpBufferCoroutine);
                }
                // 开启新的缓冲协程，并记录下来
                mpBufferCoroutine = StartCoroutine(UpdateBufferSlider(mpBufferSlider, currentvalue, maxvalue));
            }
        }

    }
}
