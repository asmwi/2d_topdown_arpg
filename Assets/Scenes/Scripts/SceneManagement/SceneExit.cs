using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneExit : MonoBehaviour
{
    [Tooltip("需要过渡的场景名称")]
    public string newSceneName;
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            TranstionInterval();
        }
    }
    private void Start()
    {
        gameObject.SetActive(false);//起始时传送门隐藏
    }
    public void TranstionInterval()
    {
        SceneLoader.instance.TransitToScene(newSceneName);
    }
}
