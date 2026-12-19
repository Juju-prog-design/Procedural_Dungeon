using UnityEngine;
using UnityEngine.SceneManagement;


public class GestionCreationDonjon : MonoBehaviour
{
    [Header("Références")]
    [Tooltip("Gestion du nb de salles")]
    [SerializeField] private GestionNbSalles gestionNbSalles;

    [Tooltip("Gestion de la difficulté")]
    [SerializeField] private GestionDifficulte gestionDifficulte;

    [Tooltip("Gestion de la seed")]
    [SerializeField] private GestionSeeds gestionSeeds;


    // Crée le donjon avec les paramètres sélectionnés
    public void CreerDonjon()
    {
        // Récupère la seed à utiliser
        if (!gestionSeeds.EssayerObtenirSeed(out int seed))
        {
            Debug.LogWarning("La seed personnalisée est invalide.");
            return;
        }

        // Enregistre les paramètres du donjon
        ParametresDonjon.nbSalles = gestionNbSalles.ObtenirNbSalles();
        ParametresDonjon.difficulte = gestionDifficulte.ObtenirDifficulte();
        ParametresDonjon.seed = seed;

        // Charge la scène du donjon
        SceneManager.LoadScene("Donjon");
    }
}