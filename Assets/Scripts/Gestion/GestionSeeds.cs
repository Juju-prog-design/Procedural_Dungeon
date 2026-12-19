using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class GestionSeeds : MonoBehaviour
{
    [Header("Références")]
    [Tooltip("Toggle permettant de choisir une seed aléatoire")]
    [SerializeField] private Toggle toggleSeedAleatoire;

    [Tooltip("Section contenant le champ de saisie de la seed")]
    [SerializeField] private GameObject sectionSeedPersonnalisee;

    [Tooltip("Champ de saisie de la seed personnalisée")]
    [SerializeField] private TMP_InputField inputFieldSeed;


    // Initialise la gestion de la seed
    void Start()
    {
        // Active la génération aléatoire par défaut
        toggleSeedAleatoire.isOn = true;

        // Actualise la visibilité du champ de saisie
        ActualiserChampSeed(toggleSeedAleatoire.isOn);

        // Ajoute l'écouteur au changement d'état du Toggle
        toggleSeedAleatoire.onValueChanged.AddListener(ActualiserChampSeed);
    }


    // Affiche ou masque le champ de saisie selon le Toggle
    void ActualiserChampSeed(bool etat)
    {
        sectionSeedPersonnalisee.SetActive(!etat);
    }


    // Récupère la seed à utiliser pour générer le donjon
    public bool EssayerObtenirSeed(out int seed)
    {
        // Génère une seed aléatoire si le Toggle est activé
        if (toggleSeedAleatoire.isOn)
        {
            seed = Random.Range(0, int.MaxValue);
            return true;
        }

        // Récupère la seed personnalisée
        return int.TryParse(inputFieldSeed.text, out seed);
    }


    // Retire l'écouteur lorsque le script est détruit
    void OnDestroy()
    {
        toggleSeedAleatoire.onValueChanged.RemoveListener(ActualiserChampSeed);
    }
}