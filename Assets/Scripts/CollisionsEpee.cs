using System.Collections.Generic;
using UnityEngine;


public class CollisionsEpee : MonoBehaviour
{
    [Header("Références")]
    [Tooltip("Animator du perso")]
    [SerializeField] private Animator animator;

    [Tooltip("Script de déplacement du perso")]
    [SerializeField] private BougePerso bougePerso;

    [Tooltip("Transform principal du perso")]
    [SerializeField] private Transform perso;


    [Space(5)]
    [Header("Dégâts")]
    [Tooltip("Dégâts infligés par une attaque normale")]
    [SerializeField] private int degatsAttaque = 1;

    [Tooltip("Dégâts infligés par une super attaque")]
    [SerializeField] private int degatsSuperAttaque = 3;


    // Indique si l'épée peut actuellement infliger des dégâts
    private bool collisionsActives = false;

    // Ennemis déjà touchés pendant l'attaque actuelle
    private readonly HashSet<Agent> ennemisTouches = new();


    // Active les collisions de l'épée
    public void ActiverCollisionsEpee()
    {
        collisionsActives = true;
    }


    // Désactive les collisions de l'épée
    public void DesactiverCollisionsEpee()
    {
        collisionsActives = false;
    }


    // Vérifie continuellement le contact avec les ennemis
    void OnTriggerStay(Collider collision)
    {
        // Récupère le script Agent de l'ennemi
        Agent ennemi = collision.GetComponentInParent<Agent>();

        // Ignore les objets qui ne sont pas des ennemis
        if (ennemi == null || !ennemi.CompareTag("Ennemi"))
            return;

        // Vérifie si les collisions de l'épée sont actives
        if (!collisionsActives)
            return;

        // Vérifie si une attaque est actuellement en cours
        if (!animator.GetBool("IsAttacking"))
            return;

        // Ignore les ennemis déjà touchés pendant cette attaque
        if (!ennemisTouches.Add(ennemi))
            return;

        // Sélectionne les dégâts selon le type d'attaque
        int degats = bougePerso.EstSuperAttaque() ? degatsSuperAttaque : degatsAttaque;

        // Inflige des dégâts à l'ennemi
        ennemi.RecevoirDegats(degats);

        // Repousse l'ennemi
        ennemi.RecevoirKnockback(perso);
    }


    // Réinitialise les ennemis touchés lorsque l'attaque est terminée
    void Update()
    {
        if (!animator.GetBool("IsAttacking"))
        {
            collisionsActives = false;
            ennemisTouches.Clear();
        }
    }
}