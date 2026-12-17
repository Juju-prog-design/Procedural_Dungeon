using System.Collections;
using UnityEngine;
using UnityEngine.AI;


public class Agent : MonoBehaviour
{
    [Header("Ennemi")]
    // Composante NavMeshAgent de l'ennemi et sa cible
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform cible;

    [Tooltip("SO contenant les caractéristiques de l'ennemi")]
    [SerializeField] private InfosEnnemis infosEnnemis;

    // Nombre de PV actuels de l'ennemi
    private int pvActuels;

    // Indique si l'ennemi est éliminé
    private bool estMort = false;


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
        // Vérifie si le SO est assigné
        if (infosEnnemis == null)
        {
            Debug.LogError("Aucun InfosEnnemis assigné à " + gameObject.name);
            enabled = false;
            return;
        }

        // Initialise les PV actuels selon les PV max du SO
        pvActuels = infosEnnemis.nbPV;

        // Active la rotation automatique de l'ennemi
        agent.updateRotation = true;
    }


    // Est appelée à chaque frame
    void Update()
    {
        // Ignore la poursuite pendant le knockback ou après la mort
        if (knockbackEnCours || estMort)
            return;

        // Donne la destination à l'ennemi
        agent.destination = cible.position;
    }


    // Reçoit les dégâts infligés par le perso
    public void RecevoirDegats(int degats)
    {
        // Ignore les dégâts si l'ennemi est déjà mort
        if (estMort || degats <= 0)
            return;

        // Retire les PV de l'ennemi sans descendre sous 0
        pvActuels = Mathf.Max(0, pvActuels - degats);

        // Vérifie si l'ennemi n'a plus de PV
        if (pvActuels <= 0)
            Mourir();
    }


    // Élimine l'ennemi
    private void Mourir()
    {
        // Indique que l'ennemi est mort
        estMort = true;

        // Arrête les coroutines en cours
        StopAllCoroutines();

        // Arrête et désactive le NavMeshAgent
        agent.isStopped = true;
        agent.enabled = false;

        // Détruit l'ennemi
        Destroy(gameObject);
    }


    // Déclenche le knockback de l'ennemi
    public void RecevoirKnockback(Transform source)
    {
        // Ignore le knockback si l'ennemi est déjà repoussé ou mort
        if (knockbackEnCours || estMort || source == null)
            return;

        // Lance le déplacement de recul
        StartCoroutine(EffectuerKnockback(source));
    }


    // Effectue le déplacement de recul
    private IEnumerator EffectuerKnockback(Transform source)
    {
        // Indique si l'ennemi est actuellement repoussé
        knockbackEnCours = true;

        // Arrête la poursuite de l'ennemi
        agent.isStopped = true;

        // Calcule la direction opposée à la source du knockback
        Vector3 direction = transform.position - source.position;
        direction.y = 0f;

        // Évite une direction nulle si les 2 positions sont identiques
        if (direction.sqrMagnitude < 0.001f)
            direction = -transform.forward;

        direction.Normalize();

        // Calcule la vitesse nécessaire pour parcourir la distance souhaitée
        float vitesse = dureeKnockback > 0f ? distanceKnockback / dureeKnockback : 0f;

        // Déplace progressivement l'ennemi
        float tempsEcoule = 0f;

        // Déplace progressivement l'ennemi
        while (tempsEcoule < dureeKnockback && !estMort)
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
        if (delaiReprisePoursuite > 0f)
            yield return new WaitForSeconds(delaiReprisePoursuite);

        // Termine le knockback
        knockbackEnCours = false;

        // Réactive la poursuite si l'ennemi est toujours vivant
        if (!estMort)
            agent.isStopped = false;
    }
}