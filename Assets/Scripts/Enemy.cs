using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{ 
   

    
    public Player targetPlayer;
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            targetPlayer.TakeDamage(10);
            
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            targetPlayer.TakeDamage(20, 30, 40);
        }
    }
}
