using System.Collections.Generic;
using UnityEngine;


public class CollisionsEpee : MonoBehaviour
{
    [Header("Références")]
    [Tooltip("Animator du perso")]
    [SerializeField] private Animator animator;

    [Tooltip("Inputs du perso")]
    [SerializeField] private StarterAssetsInputs lesInputs;

    [Tooltip("Transform principal du perso")]
    [SerializeField] private Transform perso;


    [Header("Dégâts")]
    [Tooltip("Dégâts infligés par une attaque normale")]
    [SerializeField] private int degatsAttaque = 1;

    [Tooltip("Dégâts infligés par une super attaque")]
    [SerializeField] private int degatsSuperAttaque = 3;

    // Ennemis déjà touchés pendant l'attaque actuelle
    private readonly HashSet<Agent> ennemisTouches = new();

    // Indique si une attaque était déjà en cours à la frame précédente
    private bool attaquePrecedente = false;

    // Mémorise si l'attaque actuelle est une super attaque
    private bool superAttaqueEnCours = false;


    // Vérifie continuellement le contact avec les ennemis
    void OnTriggerStay(Collider collision)
    {
        // Ignore les objets qui ne sont pas des ennemis
        if (!collision.CompareTag("Ennemi"))
            return;

        // Récupère le script Agent de l'ennemi
        Agent ennemi = collision.GetComponentInParent<Agent>();

        // Ignore les objets sans Agent
        if (ennemi == null)
            return;

        // Vérifie si une attaque est actuellement en cours
        if (!animator.GetBool("IsAttacking"))
            return;

        // Ignore les ennemis déjà touchés pendant cette attaque
        if (!ennemisTouches.Add(ennemi))
            return;

        // Sélectionne les dégâts selon le type d'attaque
        int degats = superAttaqueEnCours ? degatsSuperAttaque : degatsAttaque;

        // Inflige des dégâts à l'ennemi
        ennemi.gameObject.SendMessage("RecevoirDegats", degats, SendMessageOptions.DontRequireReceiver);

        // Repousse l'ennemi
        ennemi.RecevoirKnockback(perso);
    }


    // Vérifie le début et la fin des attaques
    void Update()
    {
        // Vérifie si une attaque est actuellement en cours
        bool attaqueEnCours = animator.GetBool("IsAttacking");

        // Détecte le début d'une nouvelle attaque
        if (attaqueEnCours && !attaquePrecedente)
        {
            // Mémorise le type d'attaque
            superAttaqueEnCours = lesInputs.superAttaque;

            // Réinitialise les ennemis touchés
            ennemisTouches.Clear();
        }

        // Réinitialise les informations lorsque l'attaque est terminée
        if (!attaqueEnCours)
        {
            superAttaqueEnCours = false;
            ennemisTouches.Clear();
        }

        // Mémorise l'état actuel de l'attaque
        attaquePrecedente = attaqueEnCours;
    }
}