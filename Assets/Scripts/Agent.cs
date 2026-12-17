using System.Collections;
using UnityEngine;
using UnityEngine.AI;


public class Agent : MonoBehaviour
{
    [Header("Ennemi")]
    // Composante NavMeshAgent de l'ennemi et sa cible
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform cible;


    [Space(5)]
    [Header("Knockback")]
    [Tooltip("Distance parcourue par l'ennemi lorsqu'il recule")]
    [SerializeField] private float distanceKnockback = 2.0f;

    [Tooltip("Durée du déplacement de recul")]
    [SerializeField] private float dureeKnockback = 0.3f;

    [Tooltip("Délai avant de reprendre la poursuite du perso")]
    [SerializeField] private float delaiReprisePoursuite = 0.5f;

    // Indique si l'ennemi est actuellement repoussé
    private bool knockbackEnCours = false;


    // Est appelée au lancement de la scène
    void Start()
    {
        // Active la rotation automatique de l'ennemi
        agent.updateRotation = true;
    }


    // Est appelée à chaque frame
    void Update()
    {
        // Ignore la poursuite pendant le knockback
        if (knockbackEnCours)
            return;

        // Donne la destination à l'ennemi
        agent.destination = cible.position;
    }


    // Déclenche le knockback de l'ennemi
    public void RecevoirKnockback(Transform source)
    {
        // Ignore le knockback si l'ennemi est déjà repoussé
        if (knockbackEnCours || source == null)
            return;

        // Lance le déplacement de recul
        StartCoroutine(EffectuerKnockback(source));
    }


    // Effectue le déplacement de recul
    private IEnumerator EffectuerKnockback(Transform source)
    {
        // Indique que le knockback est en cours
        knockbackEnCours = true;

        // Arrête la poursuite de l'ennemi
        agent.isStopped = true;

        // Calcule la direction opposée à la source du knockback
        Vector3 direction = transform.position - source.position;
        direction.y = 0f;
        direction.Normalize();

        // Calcule la vitesse nécessaire pour parcourir la distance souhaitée
        float vitesse = distanceKnockback / dureeKnockback;

        // Déplace progressivement l'ennemi
        float tempsEcoule = 0f;

        // Déplace progressivement l'ennemi
        while (tempsEcoule < dureeKnockback)
        {
            // Calcule le déplacement de cette frame
            float deplacement = vitesse * Time.deltaTime;

            // Déplace l'ennemi sur le NavMesh
            agent.Move(direction * deplacement);

            // Actualise le temps écoulé
            tempsEcoule += Time.deltaTime;

            // Met la coroutine en pause jusqu'à la prochaine frame
            yield return null;
        }

        // Attend avant de reprendre la poursuite
        yield return new WaitForSeconds(delaiReprisePoursuite);

        // Termine le knockback
        knockbackEnCours = false;

        // Réactive la poursuite
        agent.isStopped = false;
    }
}