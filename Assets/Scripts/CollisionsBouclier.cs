using System.Collections.Generic;
using UnityEngine;


public class CollisionsBouclier : MonoBehaviour
{
    [Header("Références")]
    [Tooltip("Animator du perso")]
    [SerializeField] private Animator animator;

    [Tooltip("Transform principal du perso")]
    [SerializeField] private Transform perso;

    // Ennemis actuellement en contact avec le bouclier
    private readonly HashSet<Agent> ennemisTouches = new();


    // Vérifie continuellement le contact avec les ennemis
    void OnTriggerStay(Collider collision)
    {
        // Récupère le script Agent de l'ennemi
        Agent ennemi = collision.GetComponentInParent<Agent>();

        // Ignore les objets qui ne sont pas des ennemis
        if (ennemi == null || !ennemi.CompareTag("Ennemi"))
            return;

        // Vérifie si le perso bloque actuellement
        bool blocageActif = animator.GetBool("IsBlocking");

        // Si le perso ne bloque pas, permet une future détection
        if (!blocageActif)
        {
            ennemisTouches.Remove(ennemi);
            return;
        }

        // Déclenche le knockback une seule fois par contact
        if (ennemisTouches.Add(ennemi))
            ennemi.RecevoirKnockback(perso);
    }


    // Vérifie si un ennemi touche actuellement le bouclier
    public bool EstEnContact(Agent ennemi)
    {
        return ennemisTouches.Contains(ennemi);
    }


    // Retire l'ennemi de la liste lorsqu'il quitte le bouclier
    void OnTriggerExit(Collider collision)
    {
        Agent ennemi = collision.GetComponentInParent<Agent>();

        if (ennemi != null)
            ennemisTouches.Remove(ennemi);
    }
}