using UnityEngine;


// Permet de créer un SO dans le dossier "SO"
[CreateAssetMenu(fileName = "InfosEnnemis", menuName = "SO/NouveauEnnemi")]


public class InfosEnnemis : ScriptableObject
{
    // Nb de PV de l'ennemi
    public int nbPV;
}