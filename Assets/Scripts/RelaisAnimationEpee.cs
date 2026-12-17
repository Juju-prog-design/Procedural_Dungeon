using UnityEngine;


public class RelaisAnimationEpee : MonoBehaviour
{
    // Script de collision de l'épée
    [SerializeField] private CollisionsEpee collisionsEpee;


    // Active les collisions de l'épée pendant l'attaque
    public void ActiverCollisionsEpee()
    {
        collisionsEpee.ActiverCollisionsEpee();
    }


    // Désactive les collisions de l'épée après l'attaque
    public void DesactiverCollisionsEpee()
    {
        collisionsEpee.DesactiverCollisionsEpee();
    }
}