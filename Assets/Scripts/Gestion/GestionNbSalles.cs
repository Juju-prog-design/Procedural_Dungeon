using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class GestionNbSalles : MonoBehaviour
{
    [Header("Références")]
    [Tooltip("Slider du nb de salles")]
    [SerializeField] private Slider sliderTaille;

    [Tooltip("Texte affichant le nb de salles")]
    [SerializeField] private TMP_Text texteNbSalles;


    // Initialise le Slider et son texte
    void Start()
    {
        // Verrouille le curseur dans la fenêtre de jeu
        Cursor.lockState = CursorLockMode.Confined;

        // Actualise le texte lorsque la valeur du Slider change
        sliderTaille.onValueChanged.AddListener(ActualiserTexte);

        // Affiche la valeur initiale du Slider
        ActualiserTexte(sliderTaille.value);
    }


    // Actualise le texte selon la valeur du Slider
    void ActualiserTexte(float valeur)
    {
        // Affiche le nb de salles
        texteNbSalles.text = Mathf.RoundToInt(valeur) + " salles";
    }


    // Retire l'écouteur lorsque l'objet est désactivé
    void OnDestroy()
    {
        sliderTaille.onValueChanged.RemoveListener(ActualiserTexte);
    }


    // Retourne le nb de salles sélectionné
    public int ObtenirNbSalles()
    {
        return Mathf.RoundToInt(sliderTaille.value);
    }
}