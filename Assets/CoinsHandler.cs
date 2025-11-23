using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinsHandler : MonoBehaviour
{
    public int totaleCoins = 0;


    public int AddCoins(int amount)
    {
        totaleCoins += amount;

        Debug.Log("Monete raccolte: " + totaleCoins);

        return totaleCoins;
    }
}
