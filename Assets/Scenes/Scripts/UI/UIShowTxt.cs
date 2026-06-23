using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;
public class UIShowTxt : MonoBehaviour
{
    private TextMeshProUGUI text;
    private void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
    }
    private void Start()
    {
        transform.DOMoveY(transform.position.y + 30, 0.5f);
        transform.DOScale(transform.localScale * 2, 0.2f);
        Destroy(gameObject, 0.6f);
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    public void setText(string content,Color color)
    {
        text.text = content;
        text.color = color;
    }
}
