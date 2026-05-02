using UnityEngine;

public class PlayerController : MonoBehaviour
{
    //PlayerHealth playerHealth = new PlayerHealth();

    //private void Start()
    //{
    //    playerHealth.Health= 80;
    //    playerHealth.Score = 2000;

    //    Debug.Log(playerHealth.Health);
    //    Debug.Log(playerHealth.Score);


    //}

    public int health=50;
    public string status;

    private void Update()
    {   

        //Ternary Operatörü
        if (Input.GetKeyDown(KeyCode.Space))
        {
            health -= 5;
            status=health>0? "Hayatta":"Canı Biiti";
            Debug.Log(status);
        }
    }


}
