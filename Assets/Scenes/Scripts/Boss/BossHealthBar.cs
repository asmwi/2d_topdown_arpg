using System.Collections;

using UnityEngine;
using UnityEngine.UI;

public class BossHealthBar : MonoBehaviour
{
    [Header("血条设置")]
    public Image healthBarFill;
    public Image phaseIndicator;
    public Color phase1Color = new Color(1f, 0.5f, 0f);
    public Color phase2Color = new Color(1f, 0f, 0f);
    public Text bossNameText;
    
    [Header("阶段切换特效")]
    public float flashDuration = 0.5f;
    public Color flashColor = Color.white;
    
    private BossController boss;
    private bool wasInPhase2 = false;
    private Image healthBarImage;
    
    void Start()
    {
        boss = BossController.instance;
        healthBarImage = healthBarFill.GetComponent<Image>();
        
        if (boss == null)
        {
            Debug.LogError("BossController not found in scene!");
            return;
        }
        
        UpdateHealthBar();
        UpdatePhaseIndicator();
    }
    
    void Update()
    {
        UpdateHealthBar();
        
        if (!wasInPhase2 && boss.IsInPhase2())
        {
            wasInPhase2 = true;
            StartCoroutine(PhaseTransitionEffect());
        }
    }
    
    void UpdateHealthBar()
    {
        if (boss != null && healthBarFill != null)
        {
            healthBarFill.fillAmount = Mathf.Lerp(healthBarFill.fillAmount, boss.GetHealthPercentage(), Time.deltaTime * 10f);
        }
    }
    
    void UpdatePhaseIndicator()
    {
        if (phaseIndicator != null)
        {
            phaseIndicator.color = boss != null && boss.IsInPhase2() ? phase2Color : phase1Color;
        }
    }
    
    IEnumerator PhaseTransitionEffect()
    {
        if (healthBarImage != null)
        {
            Color originalColor = healthBarImage.color;
            
            for (int i = 0; i < 3; i++)
            {
                healthBarImage.color = flashColor;
                yield return new WaitForSeconds(flashDuration / 6f);
                healthBarImage.color = originalColor;
                yield return new WaitForSeconds(flashDuration / 6f);
            }
            
            healthBarImage.color = phase2Color;
        }
        
        UpdatePhaseIndicator();
    }
}
