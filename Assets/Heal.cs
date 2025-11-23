using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Heal : MonoBehaviour
{
    private int heal = 3;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Controllo se è un player (qualsiasi player)
        LifeController lifeController = collision.GetComponent<LifeController>();

        if (lifeController != null)
        {
            lifeController.TakeHeal(heal);
            Destroy(gameObject);
        }
    }
}
