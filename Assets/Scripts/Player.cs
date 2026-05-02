using UnityEngine;

public class Player : MonoBehaviour
{
    public int health = 400;
    
    public void TakeDamage(int damageMount)
    {
        health -= damageMount;

        
    }
    public void TakeDamage(int KırmızıDusman,int MaviDusman,int YesılDusman)
    {
        health -= KırmızıDusman;
        health -= MaviDusman;
        health -= YesılDusman;

    }
}
