using UnityEngine;


public class GestionDifficulte : MonoBehaviour
{
    // Difficultés disponibles
    public enum Difficulte
    {
        Facile,
        Normal,
        Difficile
    }


    [Header("Références")]
    [Tooltip("BTN de difficulté Facile")]
    [SerializeField] private VisuelBTN BTNFacile;

    [Tooltip("BTN de difficulté Normal")]
    [SerializeField] private VisuelBTN BTNNormal;

    [Tooltip("BTN de difficulté Difficile")]
    [SerializeField] private VisuelBTN BTNDifficile;

    // Difficulté actuellement sélectionnée
    private Difficulte difficulteSelectionnee;


    // Initialise la difficulté au lancement
    void Start()
    {
        // Sélectionne la difficulté Normal par défaut
        SelectionnerDifficulte(Difficulte.Normal);
    }


    // Sélectionne la difficulté Facile
    public void SelectionnerFacile()
    {
        SelectionnerDifficulte(Difficulte.Facile);
    }


    // Sélectionne la difficulté Normal
    public void SelectionnerNormal()
    {
        SelectionnerDifficulte(Difficulte.Normal);
    }


    // Sélectionne la difficulté Difficile
    public void SelectionnerDifficile()
    {
        SelectionnerDifficulte(Difficulte.Difficile);
    }


    // Modifie la difficulté sélectionnée
    void SelectionnerDifficulte(Difficulte difficulte)
    {
        // Enregistre la difficulté sélectionnée
        difficulteSelectionnee = difficulte;

        // Actualise les états de sélection des BTN
        BTNFacile.DefinirSelection(difficulte == Difficulte.Facile);
        BTNNormal.DefinirSelection(difficulte == Difficulte.Normal);
        BTNDifficile.DefinirSelection(difficulte == Difficulte.Difficile);
    }


    // Retourne la difficulté actuellement sélectionnée
    public Difficulte ObtenirDifficulte()
    {
        return difficulteSelectionnee;
    }
}