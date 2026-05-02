using UnityEngine;

public class PlayerHealth 
{
    private int health;
   private int score;

    public int Health
    {
        get
        {
            return health;
        }

        set
        {
            health = Mathf.Clamp(value, 0, 100);
        }
            
    }
    public int Score 
    {
        get
        {
            return score;
        }
        
        
    set
        {
            score = Mathf.Clamp(value, 1, 1000);
        }
    
    
    }


}
