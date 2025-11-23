using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    private int damage = 3;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Controllo se è un player (qualsiasi player)
        LifeController lifeController = collision.GetComponent<LifeController>();

        if (lifeController != null)
        {
            lifeController.TakeDamage(damage);

            Destroy(gameObject);
        }
    }
}
