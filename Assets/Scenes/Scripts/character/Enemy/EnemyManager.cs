using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    //单例模式
    public static EnemyManager instance { get; private set; }
    [Header("敌人刷新点")]
    public Transform[] SpawnPoints;
    [Header("敌人巡逻点")]
    public Transform[] PatrolPoints;
    [Header("波次敌人")]
    public List<EnemyWave> enemyWave;
    [Header("传送门")]
    public SceneExit exitPortal;
    private bool isExitActive = false;

    public int currentindex = 0;//当前波次索引

    public int enemyCount = 0;//敌人数量

    private void Awake()
    {
        exitPortal=FindObjectOfType<SceneExit>();
        instance = this;
    }
    private void Update()
    {
        if (enemyCount == 0&&!GetLastWave())//敌人全部死亡且不是最后一波，开始下一波
        {
            StartCoroutine(nameof(startNextWaveCoroutine));
        }else if(enemyCount == 0&&GetLastWave()&&!isExitActive)//敌人全部死亡且是最后一波，游戏结束
        {
            if (exitPortal != null)
            {

                exitPortal.gameObject.SetActive(true);
                isExitActive = true;
            }
            else
            {
                UIManager.Instance.ShowGamePassPanel();
            }

        }
    }
    public bool GetLastWave() => currentindex == enemyWave.Count;
    IEnumerator startNextWaveCoroutine()
    {
        if(currentindex>=enemyWave.Count)yield break;//波次打完，退出
        List<EnemyData> enemies = enemyWave[currentindex].enemies;
        foreach(EnemyData enemyData in enemies)
        {
            for(int i=0; i < enemyData.EnemyWaveCount; i++)
            {
                GameObject enemy = Instantiate(enemyData.EnemyPrefab, GetRandomSpawnPoint(), Quaternion.identity);
                if (PatrolPoints != null)//将敌人管理器里的patrolpoints赋值给敌人预制体
                {
                    enemy.GetComponent<Enemy>().patrolPoints = PatrolPoints;
                }
                yield return new WaitForSeconds(enemyData.spawnInterval);
            }
           
        }
        currentindex++;//增加波数索引
    }
    //从敌人刷新点中获取敌人随机刷新点
    private Vector3 GetRandomSpawnPoint()
    {
        int index=Random.Range(0,SpawnPoints.Length);
        return SpawnPoints[index].position;
    }
}
[System.Serializable]
public class EnemyData {
    public GameObject EnemyPrefab;//获取敌人预制体
    public float spawnInterval;//刷新间隔
    public float EnemyWaveCount;//刷新数量
}
[System.Serializable]
public class EnemyWave//一波敌人
{
     public List<EnemyData> enemies;
}

