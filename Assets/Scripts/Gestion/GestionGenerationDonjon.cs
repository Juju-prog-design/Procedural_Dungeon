using UnityEngine;


public class GestionGenerationDonjon : MonoBehaviour
{
    // Paramètres du donjon
    private int nbSalles;
    private GestionDifficulte.Difficulte difficulte;
    private int seed;


    // Initialise les paramètres du donjon
    void Start()
    {
        // Récupère les paramètres transmis depuis la scène Accueil
        nbSalles = ParametresDonjon.nbSalles;
        difficulte = ParametresDonjon.difficulte;
        seed = ParametresDonjon.seed;

        // Initialise le générateur aléatoire avec la seed
        Random.InitState(seed);

        // Affiche les paramètres récupérés
        Debug.Log("Nb de salles : " + nbSalles);
        Debug.Log("Difficulté : " + difficulte);
        Debug.Log("Seed : " + seed);
    }
}