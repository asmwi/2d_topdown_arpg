using System.Collections;
using UnityEngine;

public class BossLaserWarning : MonoBehaviour
{
    [Header("激光预警设置")]
    public float warningDuration = 1.5f;
    public Color startColor = new Color(1f, 0f, 0f, 0.3f);
    public Color endColor = new Color(1f, 0f, 0f, 0.8f);
    public float startWidth = 0.05f;
    public float endWidth = 0.3f;

    public Transform laserSpawnPoint;
    private LineRenderer lineRenderer;
    private bool isActive = false;

    // ? 关键：对外暴露当前角度
    public float CurrentAngle { get; private set; }
    private float targetAngle;

    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        if (lineRenderer == null)
            lineRenderer = gameObject.AddComponent<LineRenderer>();

        lineRenderer.enabled = false;
        lineRenderer.startColor = startColor;
        lineRenderer.endColor = startColor;
        lineRenderer.startWidth = startWidth;
        lineRenderer.endWidth = startWidth;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
    }

    public void StartWarning(Vector2 direction)
    {
        if (isActive) return;

        Transform t = laserSpawnPoint != null ? laserSpawnPoint : transform;

        CurrentAngle = t.eulerAngles.z;
        targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        StartCoroutine(AnimateWarning());
    }

    IEnumerator AnimateWarning()
    {
        isActive = true;
        lineRenderer.enabled = true;

        float elapsed = 0f;

        while (elapsed < warningDuration)
        {
            float t = elapsed / warningDuration;

            // ? 持续更新 CurrentAngle（核心）
            CurrentAngle = Mathf.LerpAngle(CurrentAngle, targetAngle, t);

            Vector3 dir = new Vector3(
                Mathf.Cos(CurrentAngle * Mathf.Deg2Rad),
                Mathf.Sin(CurrentAngle * Mathf.Deg2Rad),
                0
            );

            Vector3 pos = laserSpawnPoint != null ? laserSpawnPoint.position : transform.position;

            Color c = Color.Lerp(startColor, endColor, t);
            lineRenderer.startColor = c;
            lineRenderer.endColor = c;

            float w = Mathf.Lerp(startWidth, endWidth, t);
            lineRenderer.startWidth = w;
            lineRenderer.endWidth = w;

            lineRenderer.SetPosition(0, pos);
            lineRenderer.SetPosition(1, pos + dir * 100f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // 最终锁定目标角度
        CurrentAngle = targetAngle;

        isActive = false;
    }

    public void StopWarning()
    {
        StopAllCoroutines();
        if(lineRenderer==null)Debug.Log("linerender is null");
        lineRenderer.enabled = false;
        isActive = false;
    }
}