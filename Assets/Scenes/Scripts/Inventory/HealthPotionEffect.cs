using UnityEngine;

[CreateAssetMenu(fileName = "HealthPotionEffect", menuName = "Inventory/Effects/Health Potion")]
public class HealthPotionEffect : ItemEffect
{
    [Header("恢复量")]
    public float healAmount = 50f;

    public override void Use(GameObject target)
    {
        if (target != null)
        {
            character playerCharacter = target.GetComponent<character>();
            if (playerCharacter != null)
            {
                playerCharacter.RestoreHealth(healAmount);
                Debug.Log($"使用生命药水，恢复 {healAmount} 点生命值");
            }
        }
    }
}
