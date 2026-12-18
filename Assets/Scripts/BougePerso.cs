using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;


public class BougePerso : MonoBehaviour
{
    [Header("Player")]
    [Tooltip("Vitesse de marche du perso")]
    [SerializeField] private float vitesseMarche = 6.0f;

    [Tooltip("Vitesse de course du perso")]
    [SerializeField] private float vitesseCourse = 15.0f;

    [Tooltip("Accélération et décélération du perso")]
    [SerializeField] private float accelerationDeceleration = 10.0f;

    [Tooltip("Vitesse de décélération du perso")]
    [SerializeField] private float deceleration = 30.0f;

    [Tooltip("Cinemachine")]
    [SerializeField] private GameObject cameraTP;

    [Tooltip("Animator du perso")]
    [SerializeField] private Animator animator;


    [Space(5)]
    [Header("Saut")]
    [Tooltip("Hauteur du saut du perso")]
    [SerializeField] private float hauteurSaut = 1.2f;

    [Tooltip("Valeur de gravité")]
    [SerializeField] private float gravite = -15.0f;

    [Tooltip("Temps nécessaire pour sauter à nouveau")]
    [SerializeField] private float delaiSaut = 0.1f;

    // Délai nécessaire pour sauter à nouveau
    private float sautTimeout;


    [Space(5)]
    [Header("Perso au sol")]
    [Tooltip("Détermine si le perso touche le sol ou non")]
    [SerializeField] private bool toucheSol = true;

    [Tooltip("Distance du perso du sol")]
    [SerializeField] private float distanceDuSol = -0.14f;

    [Tooltip("Radius du Character controller pour savoir si le perso touche au sol ou non")]
    [SerializeField] private float GroundedRadius = 0.5f;

    [Tooltip("Layer du sol")]
    [SerializeField] private LayerMask layerSol;

    // Tableau réutilisé pour détecter les colliders sous le perso
    private readonly Collider[] collidersSol = new Collider[10];


    [Space(5)]
    [Header("Vitesse")]
    // Vitesse verticale
    private float vitesseVerticale;

    // Valeur du changement de vitesse du perso
    private float changementVitesse;

    // Vélocité horizontale actuelle du perso
    private Vector3 vitesseHorizontaleActuelle;

    // Vélocité actuelle de rotation du perso
    private float vitesseRotationActuelle;

    // Indique si le perso effectue un demi-tour
    private bool demiTourEnCours = false;

    // Indique si l'animation de demi-tour a commencé
    private bool animationDemiTourDemarree = false;

    // Direction du demi-tour
    private Vector2 directionDemiTour;

    // Rotation cible du demi-tour
    private Quaternion rotationCibleDemiTour;


    [Space(5)]
    [Header("Pts de vie")]
    [SerializeField] private GameObject PV4;
    [SerializeField] private GameObject PV3;
    [SerializeField] private GameObject PV2;
    [SerializeField] private GameObject PV1;

    [Tooltip("Durée d'invincibilité après avoir reçu des dégâts")]
    [SerializeField] private float dureeInvincibilite = 1.5f;

    // Temps où le perso pourra reprendre des dégâts
    private float prochainDegatPossible = 0f;


    [Space(5)]
    [Header("Sons")]
    // GameObject avec l'effet sonore du perso
    [SerializeField] private GameObject ouch;

    // AudioSources
    //private AudioSource audioPrincipal;
    private AudioSource audioOuch;


    [Space(5)]
    [Header("Correction orientation animations")]
    [Tooltip("Décalage de rotation du modèle pendant les attaques et le blocage")]
    [Range(-90f, 90f)]
    [SerializeField] private float correctionRotationAnimation = -45f;

    // Rotation initiale locale du modèle
    private Quaternion rotationInitialeModele;

    // Transform du modèle animé
    private Transform modele;


    [Space(5)]
    [Header("Autres")]
    // Character controller du perso
    private CharacterController controller;

    // Script "StarterAssetsInputs" du perso
    private StarterAssetsInputs lesInputs;

    // Script de collision du bouclier
    [SerializeField] private CollisionsBouclier collisionsBouclier;

    // SO "InfosPerso" du perso
    [SerializeField] private InfosPerso infosPerso;

    // Demande actuelle de blocage
    private bool blocageDemandePrecedente = false;

    // Direction du déplacement au début de l'attaque
    private Vector2 directionAvantAttaque;

    // Indique si le déplacement a été relâché depuis le début de l'attaque
    private bool mouvementRelacheDepuisAttaque = false;

    // Indique si la défaite a déjà été programmée
    private bool defaiteEnAttente = false;

    // Indique si la partie est terminée
    private bool partieTerminee = false;

    // Indique si l'attaque actuelle est une super attaque
    private bool superAttaqueEnCours = false;


    // ---------------------------------------------------------------------------------------------------------------------------------------------------

    // Est appelée au lancement de la scène
    void Start()
    {
        // Verrouille le curseur dans la fenêtre de jeu
        Cursor.lockState = CursorLockMode.Confined;

        // Met à jour l'affichage initial des PV
        infosPerso.nbPV = 4;
        PointsVie();

        // Récupère le Character controller et le script "StarterAssetsInputs" du perso
        controller = GetComponent<CharacterController>();
        lesInputs = GetComponent<StarterAssetsInputs>();

        // Récupère le modèle animé et mémorise sa rotation initiale
        modele = animator.transform;
        rotationInitialeModele = modele.localRotation;

        // Réinitialise les délais de saut
        sautTimeout = delaiSaut;

        // Récupère l'AudioSource de la caméra principale et du perso
        audioOuch = ouch.GetComponent<AudioSource>();
        //GameObject cameraPrincipale = GameObject.Find("Main Camera");
        //audioPrincipal = cameraPrincipale.GetComponent<AudioSource>();

        // Affiche le panneau du début
        //panneauDebut.SetActive(true);

        // Invoque la méthode "EnleverPanneaux" dans 3 secondes
        //Invoke(nameof(EnleverPanneaux), 3f);
    }


    // Est appelée à chaque frame
    void Update()
    {
        // Arrête l'exécution si la partie est terminée
        if (partieTerminee)
            return;

        // Exécute les méthodes suivantes à chaque frame
        VerifierSol();
        Bouge();
        EffectuerDemiTour();
        Attaque();
        Bloquer();
        CorrigerRotationAnimation();
        SautEtGravite();
    }


    // -----------------------------------------------------------------------CINEMACHINES + BOUGE------------------------------------------------------------------

    // Déplacement du perso en 3e personne
    private void Bouge()
    {
        // Récupère les entrées du perso
        Vector2 direction = lesInputs.bouge;

        // Arrête le déplacement pendant une attaque
        if (animator.GetBool("IsAttacking") || EstAttaqueEnCours())
        {
            vitesseHorizontaleActuelle = Vector3.zero;
            changementVitesse = 0.0f;
            animator.SetFloat("Vitesse", 0.0f);

            // Conserve la gravité pendant l'attaque
            controller.Move(Vector3.up * (vitesseVerticale * Time.deltaTime));
            return;
        }

        // Récupère la dernière direction demandée pour détecter un changement de direction
        Vector2 directionPrecedente = directionDemiTour;

        // Vérifie si la nouvelle direction est presque opposée à la précédente
        bool directionOpposee = direction.sqrMagnitude > 0.01f && directionPrecedente.sqrMagnitude > 0.01f && Vector2.Dot(direction.normalized, directionPrecedente.normalized) < -0.95f;

        // Déclenche le demi-tour uniquement si le perso est déjà en mouvement
        if (directionOpposee && !demiTourEnCours && changementVitesse > 0.1f && toucheSol && !lesInputs.bloquer && !lesInputs.saute && !animator.GetBool("IsAttacking")
            && !animator.GetBool("IsDead"))
        {
            // Déclenche le demi-tour
            demiTourEnCours = true;

            // Calcule la rotation cible à 180° de l'orientation actuelle
            rotationCibleDemiTour = Quaternion.Euler(0f, transform.eulerAngles.y + 180f, 0f);

            // Informe l'Animator du demi-tour
            animator.SetBool("IsTurning", true);
        }

        // Mémorise la direction demandée
        if (direction.sqrMagnitude > 0.01f)
            directionDemiTour = direction;

        // Détermine la vitesse souhaitée
        float vitesseVoulue = lesInputs.cours ? vitesseCourse : vitesseMarche;

        // Récupère l'angle horizontal de la caméra pour orienter le déplacement
        float angleCamera = cameraTP.transform.eulerAngles.y;

        // Calcule la direction du déplacement selon la caméra
        Vector3 directionDeplacement = Quaternion.Euler(0f, angleCamera, 0f) * new Vector3(direction.x, 0f, direction.y);

        // Normalise la direction pour éviter une vitesse diagonale supérieure
        directionDeplacement.Normalize();


        // Vérifie si le joueur demande actuellement un blocage au sol
        bool blocageEnCours = lesInputs.bloquer && toucheSol;

        // Vérifie si le joueur commence une attaque ou un blocage
        bool actionDemarree = (lesInputs.attaque || lesInputs.superAttaque || (blocageEnCours && !blocageDemandePrecedente));

        // Détermine la rotation souhaitée du perso
        if (directionDeplacement.sqrMagnitude > 0.01f && !demiTourEnCours)
        {
            // Calcule l'angle vers lequel le perso doit tourner
            float angleCible = Mathf.Atan2(directionDeplacement.x, directionDeplacement.z) * Mathf.Rad2Deg;

            // Termine instantanément la rotation lorsque le perso commence une action
            if (actionDemarree)
            {
                transform.rotation = Quaternion.Euler(0f, angleCible, 0f);
                vitesseRotationActuelle = 0f;
            }

            // Oriente progressivement le perso pendant les déplacements normaux
            else if (!blocageEnCours)
            {
                // Calcule progressivement l'angle actuel en direction de l'angle cible
                float angleActuel = Mathf.SmoothDampAngle(transform.eulerAngles.y, angleCible, ref vitesseRotationActuelle, 0.1f);

                // Applique la nouvelle rotation au perso
                transform.rotation = Quaternion.Euler(0f, angleActuel, 0f);
            }
        }

        // Déplace le perso
        Deplacer(directionDeplacement, vitesseVoulue);
    }


    // Gère la rotation du perso pendant un demi-tour
    private void EffectuerDemiTour()
    {
        // Ignore la méthode si aucun demi-tour n'est en cours
        if (!demiTourEnCours)
            return;

        // Vérifie si l'animation de demi-tour a commencé
        if (EstAnimationDemiTourEnCours())
            animationDemiTourDemarree = true;

        // Vérifie si la rotation cible est atteinte
        if (Quaternion.Angle(transform.rotation, rotationCibleDemiTour) < 1f)
        {
            // Applique précisément la rotation cible pour terminer le demi-tour
            transform.rotation = rotationCibleDemiTour;

            // Termine le demi-tour uniquement après la fin de l'animation
            if (animationDemiTourDemarree)
            {
                demiTourEnCours = false;
                animationDemiTourDemarree = false;
                animator.SetBool("IsTurning", false);
            }

            // Évite de poursuivre le calcul de rotation une fois la cible atteinte
            return;
        }

        // Fait pivoter progressivement le perso vers la rotation cible
        transform.rotation = Quaternion.RotateTowards(transform.rotation, rotationCibleDemiTour, 360f * Time.deltaTime);
    }


    // Vérifie si une animation de demi-tour est en cours
    private bool EstAnimationDemiTourEnCours()
    {
        // Récupère l'état actuel de l'Animator
        AnimatorStateInfo etatActuel = animator.GetCurrentAnimatorStateInfo(0);

        // Vérifie si l'état actuel est une animation de demi-tour
        bool demiTourActuel = etatActuel.shortNameHash == Animator.StringToHash("Walk Turn") || etatActuel.shortNameHash == Animator.StringToHash("Run Turn");

        // Vérifie si l'Animator est en train de quitter l'animation de demi-tour
        if (animator.IsInTransition(0))
        {
            // Récupère le prochain état que l'Animator prévoit de jouer
            AnimatorStateInfo prochainEtat = animator.GetNextAnimatorStateInfo(0);

            // Vérifie si le prochain état correspond à une animation de demi-tour
            bool prochainDemiTour = prochainEtat.shortNameHash == Animator.StringToHash("Walk Turn") || prochainEtat.shortNameHash == Animator.StringToHash("Run Turn");

            // Si la prochaine animation n'est pas un demi-tour, le demi-tour est terminé
            if (!prochainDemiTour)
                return false;
        }

        // Retourne le résultat de la vérification de l'état actuel
        return demiTourActuel;
    }


    // Accélération, décélération et déplacement du perso
    void Deplacer(Vector3 direction, float vitesseVoulue)
    {
        // Calcule la vitesse horizontale souhaitée
        Vector3 vitesseVoulueHorizontale = direction * vitesseVoulue;

        // Vérifie si le perso change de direction
        bool changeDirection = vitesseVoulueHorizontale.sqrMagnitude > 0.01f && vitesseHorizontaleActuelle.sqrMagnitude > 0.01f &&
            Vector3.Dot(vitesseHorizontaleActuelle.normalized, vitesseVoulueHorizontale.normalized) < 0.95f;

        // Détermine la vitesse de changement
        float vitesseChangement;

        if (vitesseVoulueHorizontale == Vector3.zero || changeDirection)
            vitesseChangement = deceleration;

        else
            vitesseChangement = accelerationDeceleration;

        // Arrête le déplacement horizontal pendant le demi-tour
        if (demiTourEnCours)
            vitesseHorizontaleActuelle = Vector3.zero;

        // Applique progressivement la vitesse souhaitée
        else
            vitesseHorizontaleActuelle = Vector3.MoveTowards(vitesseHorizontaleActuelle, vitesseVoulueHorizontale, vitesseChangement * Time.deltaTime);

        // Calcule la vitesse actuelle
        float vitesse = vitesseHorizontaleActuelle.magnitude;

        // Calcule la direction du déplacement relativement au perso
        Vector3 directionLocale = transform.InverseTransformDirection(vitesseHorizontaleActuelle.normalized);

        // Transmet la direction au Blend Tree de blocage
        animator.SetFloat("DirectionX", directionLocale.x, 0.1f, Time.deltaTime);
        animator.SetFloat("DirectionY", directionLocale.z, 0.1f, Time.deltaTime);

        // Calcule la vitesse de l'animation uniquement en dehors du demi-tour
        if (!demiTourEnCours)
        {
            // Calcule la vitesse d'animation en fonction de la vitesse réelle du perso
            float seuilVitesse = Mathf.Approximately(vitesseVoulue, vitesseCourse) ? 6.0f : 2.0f;
            float progressionVitesse = vitesseVoulue > 0.0f ? Mathf.Clamp01(vitesse / vitesseVoulue) : 0.0f;
            float vitesseAnimation = progressionVitesse * seuilVitesse;

            changementVitesse = Mathf.Lerp(changementVitesse, vitesseAnimation, Time.deltaTime * accelerationDeceleration);

            if (changementVitesse < 0.01f)
                changementVitesse = 0;

            animator.SetFloat("Vitesse", changementVitesse);
        }

        // Déplace le perso horizontalement et verticalement
        controller.Move(vitesseHorizontaleActuelle * Time.deltaTime + Vector3.up * (vitesseVerticale * Time.deltaTime));
    }


    // Corrige l'orientation visuelle du modèle pendant les attaques et le blocage
    private void CorrigerRotationAnimation()
    {
        // Vérifie si une attaque ou un blocage est actif
        bool actionActive = animator.GetBool("IsAttacking") || EstAttaqueEnCours() || animator.GetBool("IsBlockRequested");

        // Applique la correction ou restaure la rotation initiale
        Quaternion rotationCible = actionActive ? rotationInitialeModele * Quaternion.Euler(0f, correctionRotationAnimation, 0f) : rotationInitialeModele;

        // Applique la rotation au modèle
        modele.localRotation = rotationCible;
    }


    // ------------------------------------------------------------------------ATTAQUE----------------------------------------------------------------


    // Gestion des attaques du perso
    void Attaque()
    {
        // Bool de l'attaque du perso
        bool attaqueEnCours = animator.GetBool("IsAttacking") || EstAttaqueEnCours();

        // Si une attaque est en cours
        if (attaqueEnCours)
        {
            // Détecte si le joueur a relâché le déplacement pendant l'attaque
            if (lesInputs.bouge.sqrMagnitude <= 0.01f)
                mouvementRelacheDepuisAttaque = true;

            // Récupère l'état actuel de l'Animator
            AnimatorStateInfo etatActuel = animator.GetCurrentAnimatorStateInfo(0);

            // Vérifie si l'animation d'attaque est terminée
            bool animationTerminee = etatActuel.IsTag("Attack") && etatActuel.normalizedTime >= 1.0f;

            // Vérifie si le joueur demande une autre action
            bool demandeDeplacement = mouvementRelacheDepuisAttaque && lesInputs.bouge.sqrMagnitude > 0.01f;
            bool demandeSaut = lesInputs.saute && toucheSol;
            bool demandeBlocage = lesInputs.bloquer && toucheSol;

            // Termine l'attaque si une autre action est demandée ou si l'animation est terminée
            if (animationTerminee || demandeDeplacement || demandeSaut || demandeBlocage)
            {
                animator.SetBool("IsAttacking", false);
                superAttaqueEnCours = false;
            }

            // Ignore les nouvelles demandes d'attaque pendant une attaque
            lesInputs.attaque = false;
            lesInputs.superAttaque = false;
            return;
        }

        // Vérifie si le perso est en train de bloquer
        bool blocageEnCours = animator.GetBool("IsBlocking");

        // Empêche les attaques pendant le blocage ou lorsque le perso est en l'air
        if (blocageEnCours || !toucheSol)
        {
            lesInputs.attaque = false;
            lesInputs.superAttaque = false;
            return;
        }

        // Vérifie si le curseur est sur un BTN qui bloque les attaques
        if (lesInputs.attaque || lesInputs.superAttaque)
        {
            if (EventSystem.current != null)
            {
                PointerEventData donneesPointeur = new(EventSystem.current)
                {
                    position = Mouse.current.position.ReadValue()
                };

                List<RaycastResult> resultats = new();
                EventSystem.current.RaycastAll(donneesPointeur, resultats);

                foreach (RaycastResult resultat in resultats)
                {
                    CurseurBTN bouton = resultat.gameObject.GetComponentInParent<CurseurBTN>();

                    if (bouton != null && bouton.BloquerAttaque())
                    {
                        lesInputs.attaque = false;
                        lesInputs.superAttaque = false;
                        return;
                    }
                }
            }
        }

        // Super attaque
        if (lesInputs.superAttaque)
        {
            // Enregistre l'état du déplacement au début de l'attaque
            directionAvantAttaque = lesInputs.bouge;
            mouvementRelacheDepuisAttaque = directionAvantAttaque.sqrMagnitude <= 0.01f;

            // Indique que l'attaque actuelle est une super attaque
            superAttaqueEnCours = true;

            animator.SetBool("IsAttacking", true);
            animator.ResetTrigger("Attack");
            animator.SetTrigger("SuperAttack");

            lesInputs.superAttaque = false;
            lesInputs.attaque = false;
        }

        // Attaque normale
        else if (lesInputs.attaque)
        {
            // Enregistre l'état du déplacement au début de l'attaque
            directionAvantAttaque = lesInputs.bouge;
            mouvementRelacheDepuisAttaque = directionAvantAttaque.sqrMagnitude <= 0.01f;

            // Indique que l'attaque actuelle est une attaque normale
            superAttaqueEnCours = false;

            animator.SetBool("IsAttacking", true);
            animator.ResetTrigger("SuperAttack");
            animator.SetTrigger("Attack");

            lesInputs.attaque = false;
            lesInputs.superAttaque = false;
        }
    }


    // Indique si le perso effectue une super attaque
    public bool EstSuperAttaque()
    {
        return superAttaqueEnCours;
    }


    // Vérifie si une animation d'attaque est actuellement en cours
    bool EstAttaqueEnCours()
    {
        // Vérifie si l'état actuel de l'Animator possède le tag "Attack"
        bool attaqueEnCours = animator.GetCurrentAnimatorStateInfo(0).IsTag("Attack");

        // Vérifie aussi la prochaine animation si une transition est en cours
        if (animator.IsInTransition(0))
            attaqueEnCours |= animator.GetNextAnimatorStateInfo(0).IsTag("Attack");

        // Retourne si une animation d'attaque est actuellement jouée ou en transition
        return attaqueEnCours;
    }


    // ------------------------------------------------------------------------BLOCK----------------------------------------------------------------

    // Gestion du blocage avec le bouclier
    void Bloquer()
    {
        // Vérifie si une animation d'attaque est actuellement en cours
        bool attaqueEnCours = EstAttaqueEnCours();

        // Le blocage peut être demandé uniquement si le perso touche le sol
        bool demandeBlocage = lesInputs.bloquer && toucheSol;

        // Interrompt l'attaque si le joueur demande un blocage
        if (attaqueEnCours && demandeBlocage)
            animator.SetBool("IsAttacking", false);

        // Indique à l'Animator que le joueur demande un blocage
        animator.SetBool("IsBlockRequested", demandeBlocage);

        // Déclenche l'entrée dans la sous-machine Block uniquement au début du blocage
        if (demandeBlocage && !blocageDemandePrecedente)
            animator.SetTrigger("Block");

        // Mémorise la demande actuelle de blocage
        blocageDemandePrecedente = demandeBlocage;

        // Récupère l'identifiant de l'état actuellement joué dans l'Animator
        int etatActuel = animator.GetCurrentAnimatorStateInfo(0).shortNameHash;

        // Vérifie si le perso se trouve dans un état où le bouclier est considéré comme actif
        bool blocageActif = etatActuel == Animator.StringToHash("Block Idle") || etatActuel == Animator.StringToHash("Block Walk") ||
            etatActuel == Animator.StringToHash("Block Run") || etatActuel == Animator.StringToHash("Block Damage");

        // Le blocage est actif uniquement si le joueur le demande et si le perso se trouve dans l'un des états autorisés
        animator.SetBool("IsBlocking", demandeBlocage && blocageActif);
    }


    // ------------------------------------------------------------------------DÉSACTIVATION----------------------------------------------------------------

    // Désactive l'Audio source des pièces et de la douleur du perso
    void DesactiveSons()
    {
        audioOuch.enabled = false;
    }


    // Enlève les panneaux actifs
    void EnleverPanneaux()
    {
        //panneauDebut.SetActive(false);
    }


    // ------------------------------------------------------------------------COLLISIONS-------------------------------------------------------------------

    // Quand le perso entre en collision avec qq
    void OnTriggerEnter(Collider collision)
    {
        // Ignore les collisions si la partie est terminée
        if (partieTerminee)
            return;

        // Collision avec les ennemis
        if (collision.CompareTag("Ennemi"))
        {
            // Récupère le script Agent de l'ennemi
            Agent ennemi = collision.GetComponentInParent<Agent>();

            // Ignore les objets sans Agent
            if (ennemi == null)
                return;

            // Vérifie si le perso bloque et si l'ennemi touche réellement le bouclier
            if (animator.GetBool("IsBlocking") && collisionsBouclier.EstEnContact(ennemi))
            {
                animator.SetTrigger("BlockDamage");
                return;
            }

            // Ignore la collision si le perso est encore invincible
            if (Time.time < prochainDegatPossible)
                return;

            // Définit le moment où le perso pourra subir de nouveaux dégâts
            prochainDegatPossible = Time.time + dureeInvincibilite;

            // Diminue les PV sans passer sous 0
            infosPerso.nbPV = Mathf.Max(0, infosPerso.nbPV - 1);

            // Active le son de douleur
            audioOuch.enabled = true;

            // Déclenche l'animation de dégâts
            animator.SetTrigger("IsDamaged");

            // Affiche les PV mis à jour
            PointsVie();

            // Désactive les sons temporaires après 1 seconde
            Invoke(nameof(DesactiveSons), 1f);
        }
    }


    // Gestion des PV du perso
    void PointsVie()
    {
        // Empêche d'avoir moins de 0 PV ou plus de 4 PV
        infosPerso.nbPV = Mathf.Clamp(infosPerso.nbPV, 0, 4);

        // Tableau contenant les 4 coeurs
        GameObject[] coeurs = { PV1, PV2, PV3, PV4 };

        // Parcourt les 4 coeurs
        for (int i = 0; i < coeurs.Length; i++)
        {
            // Détermine si le coeur doit être visible
            bool actif = i < infosPerso.nbPV;
            coeurs[i].SetActive(actif);

            // Récupère l'Animator du coeur
            Animator animatorCoeur = coeurs[i].GetComponent<Animator>();

            // Anime uniquement le coeur correspondant aux PV actuels
            animatorCoeur.enabled = (i == infosPerso.nbPV - 1);
        }

        // Si le perso n'a plus de PV
        if (infosPerso.nbPV == 0 && !defaiteEnAttente)
        {
            // Empêche de terminer la partie plusieurs fois
            defaiteEnAttente = true;
            partieTerminee = true;

            // Déclenche l'animation de mort
            animator.SetBool("IsDead", true);
        }
    }


    // ------------------------------------------------------------------------VICTOIRE + DÉFAITE--------------------------------------------------------

    // Termine la partie et charge la scène correspondante
    void TerminerPartie(string nomScene)
    {
        // Empêche de terminer la partie plusieurs fois
        if (partieTerminee)
            return;

        partieTerminee = true;

        // Arrête les musiques
        //audioPrincipal.enabled = false;

        // Charge la scène correspondante
        //SceneManager.LoadScene(nomScene);
    }


    // Aller à la scène de victoire
    void SceneVictoire()
    {
        //TerminerPartie("Victory");
    }


    // Aller à la scène de défaite
    void SceneDefaite()
    {
        //TerminerPartie("Defeat");
    }


    // ------------------------------------------------------------------------SAUT-------------------------------------------------------------------

    // Détermine si le perso touche au sol ou non (création d'une sphère sous le perso)
    void VerifierSol()
    {
        // Position de la sphère sous le perso
        Vector3 spherePosition = transform.position + Vector3.up * distanceDuSol;

        // Vérifie quels colliders se trouvent dans la sphère
        int nbColliders = Physics.OverlapSphereNonAlloc(spherePosition, GroundedRadius, collidersSol, layerSol, QueryTriggerInteraction.Ignore);

        // Détermine si le perso touche le sol
        toucheSol = nbColliders > 0;

        // Met à jour l'Animator
        animator.SetBool("IsGrounded", toucheSol);
    }


    // Affiche la zone de détection du sol lorsque le perso est sélectionné dans la scène
    void OnDrawGizmosSelected()
    {
        // Position de la sphère sous le perso
        Vector3 spherePosition = transform.position + Vector3.up * distanceDuSol;

        // Affiche la sphère de détection en jaune
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(spherePosition, GroundedRadius);
    }


    // Permet au perso de sauter et applique la gravité
    void SautEtGravite()
    {
        // Vitesse maximale de chute
        float vitesseFinale = -53.0f;

        // Calcule la nouvelle vitesse verticale en appliquant la gravité
        if (vitesseVerticale > vitesseFinale)
            vitesseVerticale = Mathf.Max(vitesseVerticale + gravite * Time.deltaTime, vitesseFinale);

        // Vérifie si le perso est en train de bloquer
        bool blocageEnCours = animator.GetBool("IsBlocking");

        // Gère le saut et le délai avant de pouvoir sauter à nouveau lorsque le perso touche le sol
        if (toucheSol)
        {
            // Empêche la vélocité de baisser à l'infini quand le perso touche au sol
            if (vitesseVerticale < 0.0f)
                vitesseVerticale = -2f;

            // Si on appuie sur la barre d'espace, que le délai est terminé et qu'aucune action ne bloque le saut
            if (lesInputs.saute && sautTimeout <= 0.0f && !blocageEnCours)
            {
                vitesseVerticale = Mathf.Sqrt(hauteurSaut * -2f * gravite);
                animator.SetBool("IsJumping", true);
                lesInputs.saute = false;
            }

            // Diminue le délai pour sauter à nouveau
            if (sautTimeout > 0.0f)
                sautTimeout -= Time.deltaTime;
        }

        // Sinon, gère la réinitialisation du délai et des entrées lorsque le perso est en l'air
        else
        {
            // Réinitialise le délai pour sauter à nouveau
            sautTimeout = delaiSaut;

            // Ignore une nouvelle pression de saut pendant que le perso est en l'air
            lesInputs.saute = false;
        }

        // Termine l'état de saut lorsque le perso retouche le sol
        if (toucheSol && vitesseVerticale <= 0.0f)
            animator.SetBool("IsJumping", false);
    }
}