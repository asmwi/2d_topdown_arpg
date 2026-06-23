using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class timecontroller : MonoBehaviour
{
    [Range(0f,2f)]public float DefaultTimeScale=1;//默认时间速度
    [Header("子弹时间")]
    [SerializeField,Range(0f,2f)]float bullettime;//子弹时间速度
   [SerializeField]private float timeRecoveryDur;//过渡到默认时间所用时间
    private GUIStyle laberTime;
    public static timecontroller Instance { get; private set; }
    private void Awake()
    {
        Instance = this;
        Time.timeScale = DefaultTimeScale;
        
    }
    private void Start()
    {
        laberTime = new GUIStyle();
        laberTime.fontSize = 100;
        laberTime.normal.textColor = Color.white;
    }
    public void BulletTime()
    {
        Time.timeScale = bullettime;
        StartCoroutine(nameof(TimeRecoveryCoroutine));
    }
    private void OnGUI()
    {
        //GUI.Label(new Rect(10,10,100,80),"scale time="+Time.timeScale,laberTime);
    }
    IEnumerator TimeRecoveryCoroutine()
    {
        float ratio = 0f;
        while(ratio<1f)
        {
            ratio += Time.unscaledDeltaTime/timeRecoveryDur;
            Time.timeScale=Mathf.Lerp(bullettime,DefaultTimeScale,ratio);
            yield return null;
        }
    }
}
