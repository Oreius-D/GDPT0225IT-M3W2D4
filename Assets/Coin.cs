using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    private int coins = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Controllo se è un player (qualsiasi player)
        CoinsHandler coinsHandler = collision.GetComponent<CoinsHandler>();

        if (coinsHandler != null)
        {
            coinsHandler.AddCoins(coins);
            Destroy(gameObject);
        }
    }
}
