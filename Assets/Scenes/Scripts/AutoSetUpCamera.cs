using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoSetUpCamera : MonoBehaviour
{
    player player;
    private void Awake()
    {
        CinemachineVirtualCamera camera= GetComponent<CinemachineVirtualCamera>();
        player = FindObjectOfType<player>();
        if (player != null)
        {
            camera.Follow = player.transform;
        }
    }
}
