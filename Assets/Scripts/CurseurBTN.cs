using UnityEngine;


public class CurseurBTN : MonoBehaviour
{
    [Tooltip("Indique si ce BTN doit empêcher les attaques")]
    [SerializeField] private bool bloquerAttaque = false;


    // Indique si ce BTN bloque les attaques
    public bool BloquerAttaque()
    {
        return bloquerAttaque;
    }
}