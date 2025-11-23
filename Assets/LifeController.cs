using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifeController : MonoBehaviour
{
    public int health = 10;

    public int TakeDamage(int damage)
    {
        health = Mathf.Max(0, health - damage);

        if (health > 0)
            Debug.Log("Vita rimasta: " + health);
        else
        {
            Debug.Log("Il giocatore è stato sconfitto");
            Destroy(gameObject);
        }

        return health;
    }

    public int TakeHeal(int amount)
    {
        health = health + amount;

        Debug.Log("Vita rimasta: " + health);

        return health;
    }
}
