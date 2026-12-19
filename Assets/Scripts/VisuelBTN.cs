using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class VisuelBTN : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Références")]
    [Tooltip("Image du BTN")]
    [SerializeField] private Image image;

    [Tooltip("Image blanche derrière le BTN sélectionné")]
    [SerializeField] private Image fondSelection;


    [Space(5)]
    [Header("Couleurs")]
    [Tooltip("Couleur par défaut")]
    [SerializeField] private Color couleurDefaut = Color.white;

    [Tooltip("Couleur lorsque le curseur survole le BTN")]
    [SerializeField] private Color couleurSurvolee = Color.white;

    [Tooltip("Couleur lorsque le BTN est pressé")]
    [SerializeField] private Color couleurPressee = Color.white;

    [Tooltip("Couleur lorsque le BTN est sélectionné")]
    [SerializeField] private Color couleurSelectionnee = Color.white;


    // Indique si le BTN est sélectionné
    private bool selectionne = false;

    // Indique si le curseur survole le BTN
    private bool survole = false;

    // Indique si le BTN est pressé
    private bool presse = false;


    // Initialise le BTN
    void Awake()
    {
        // Récupère les composants si les références sont absentes
        if (image == null)
            image = GetComponent<Image>();

        // Désactive le fond de sélection au départ
        fondSelection.enabled = false;

        // Actualise l'apparence du BTN
        ActualiserApparence();
    }


    // Détecte le survol du BTN
    public void OnPointerEnter(PointerEventData donneesPointeur)
    {
        survole = true;

        ActualiserApparence();
    }


    // Détecte la sortie du curseur du BTN
    public void OnPointerExit(PointerEventData donneesPointeur)
    {
        survole = false;
        presse = false;

        ActualiserApparence();
    }


    // Détecte lorsque le BTN est pressé
    public void OnPointerDown(PointerEventData donneesPointeur)
    {
        presse = true;

        ActualiserApparence();
    }


    // Détecte lorsque le BTN est relâché
    public void OnPointerUp(PointerEventData donneesPointeur)
    {
        presse = false;

        ActualiserApparence();
    }


    // Modifie l'état de sélection du BTN
    public void DefinirSelection(bool etat)
    {
        selectionne = etat;

        ActualiserApparence();
    }


    // Actualise les couleurs et le fond de sélection du BTN
    void ActualiserApparence()
    {
        // Applique la couleur selon la priorité des états
        if (presse)
            image.color = couleurPressee;

        else if (survole)
            image.color = couleurSurvolee;

        else if (selectionne)
            image.color = couleurSelectionnee;

        else
            image.color = couleurDefaut;

        // Affiche le fond blanc uniquement si le BTN est sélectionné
        fondSelection.enabled = selectionne;
    }
}