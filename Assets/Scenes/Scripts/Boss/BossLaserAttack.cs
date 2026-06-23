using System.Collections;
using UnityEngine;

public class BossLaserAttack : MonoBehaviour
{
    [Header("激光攻击设置")]
    public float damage = 50f;
    public float laserWidth = 0.5f;
    public Color laserColor = Color.red;
    public LayerMask playerLayer;

    [Header("激光行为")]
    public float rotationSpeed = 60f;

    public Transform laserSpawnPoint;

    private LineRenderer lineRenderer;
    private bool isActive = false;
    private Coroutine damageCoroutine;

    private float currentAngle;
    private Vector3 currentDir;

    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        if (lineRenderer == null)
            lineRenderer = gameObject.AddComponent<LineRenderer>();

        lineRenderer.enabled = false;
        lineRenderer.startColor = laserColor;
        lineRenderer.endColor = laserColor;
        lineRenderer.startWidth = laserWidth;
        lineRenderer.endWidth = laserWidth;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
    }

    // ? 新增：由外部传入起始角度
    public void SetStartAngle(float angle)
    {
        currentAngle = angle;
    }

    public void StartLaserAttack()
    {
        if (isActive) return;

        isActive = true;
        lineRenderer.enabled = true;

        damageCoroutine = StartCoroutine(LaserDamageCheck());
    }

    public void StopLaserAttack()
    {
        isActive = false;
        lineRenderer.enabled = false;

        if (damageCoroutine != null)
        {
            StopCoroutine(damageCoroutine);
            damageCoroutine = null;
        }
    }

    void LateUpdate()
    {
        if (!isActive) return;

        Vector3 pos = laserSpawnPoint != null ? laserSpawnPoint.position : transform.position;

        // ? 从“预警角度”继续运动
        currentAngle += rotationSpeed * Time.deltaTime;

        currentDir = new Vector3(
            Mathf.Cos(currentAngle * Mathf.Deg2Rad),
            Mathf.Sin(currentAngle * Mathf.Deg2Rad),
            0
        );

        lineRenderer.SetPosition(0, pos);
        lineRenderer.SetPosition(1, pos + currentDir * 100f);
    }

    IEnumerator LaserDamageCheck()
    {
        while (isActive)
        {
            Vector3 pos = laserSpawnPoint != null ? laserSpawnPoint.position : transform.position;

            RaycastHit2D hit = Physics2D.Raycast(pos, currentDir, 100f, playerLayer);

            if (hit.collider != null)
            {
                character player = hit.collider.GetComponent<character>();
                if (player != null)
                {
                    player.takeDamage(1);
                }
            }

            yield return null;
        }
    }
}