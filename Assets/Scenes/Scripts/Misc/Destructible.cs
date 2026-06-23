using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destructible : MonoBehaviour
{
   
    public GameObject destroyVFX;//物品破坏特效
    private PickUpSpawner pickupSpawner;
    private void Awake()
    {
        pickupSpawner = GetComponent<PickUpSpawner>();
    }
    public void Destroy()
    {
        if (destroyVFX!= null)
        {
            Instantiate(destroyVFX, transform.position, transform.rotation);
        }
        pickupSpawner.dropItems();
        Destroy(gameObject);
    }
    
}
