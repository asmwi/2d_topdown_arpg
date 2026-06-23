using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneLoader : MonoBehaviour
{
    public static SceneLoader instance { get; private set; }
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
          
        }
        else if(instance != this)

        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);
    }
    public void TransitToScene(string sceneName)
    {
        StartCoroutine(TransitionCoroutine(sceneName));
    }
    
    public IEnumerator TransitionCoroutine(string newsceneName)
    {
        //切换场景前先保存持久化数据
        GameManager.Instance.SaveData();
        //接着淡出当前场景
        yield return StartCoroutine(ScreenFader.Instance.FadeSceneOut());
        //异步加载新场景
        yield return  SceneManager.LoadSceneAsync(newsceneName);
        //加载持久化的数据
        GameManager.Instance.LoadData();
        //获取目标场景过渡的位置
        SceneEntrance entrance = FindObjectOfType<SceneEntrance>();
        //设置游戏对象进入场景的位置
        SetEntrancePos(entrance);
        //淡入新场景
        yield return StartCoroutine(ScreenFader.Instance.FadeSceneIn());
        //销毁旧场景
    }
    private void SetEntrancePos(SceneEntrance entrance)
    {
        if (entrance == null) return;//场景入口为空,则不设置位置
        Transform entrancetransform=entrance.transform;
        player.Instance.transform.position = entrancetransform.position;
    }
}
