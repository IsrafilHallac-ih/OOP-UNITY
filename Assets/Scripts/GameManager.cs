using UnityEngine;
using System.Collections.Generic;

using Game.Character;
using Game.Enemy;
public class GameManager : MonoBehaviour
{
    // ----------Listeler konusu------------

    //List<string> envanter = new List<string>();
    //void Start()
    //{
    //    envanter.Add("kýlýc");
    //    envanter.Add("kalkan");
    //    envanter.Add("yay");

    //    envanter.Remove("kalkan");
    //    envanter.Insert(1, "iksir");

    //    foreach (var item in envanter)
    //    {
    //       Debug.Log(item);

    //    }

    //    if (envanter.Contains("kalkan"))
    //    {
    //        Debug.Log("kalkan objesi var");
    //    }else
    //    {
    //        Debug.Log("kalkan objesi yok");
    //    }
    //}

    //-----------Dictinary Kavramý--------------

    //Dictionary<string, int> scoreTable = new Dictionary<string, int>()
    //{
    //    {"Tomris",5000 },
    //    {"Alper Tunga",3000 }
    //};

    //private void Start()
    //{
    //    scoreTable.Remove("Tomris");
    //    scoreTable.Add("Özge", 8000);

    //    foreach (var item in scoreTable)
    //    {
    //        Debug.Log(item);
    //    }


    //}


    //-------------------NameSpace Kavramý-------
    private void Start()
    {
        Game.Character.HeroForce heroForce = new Game.Character.HeroForce();
        Game.Enemy.HeroForce enemyForce = new Game.Enemy.HeroForce();

        heroForce.Defence();
        enemyForce.Defence();
    }

}
