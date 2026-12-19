using UnityEngine;
using UnityEngine.SceneManagement;


public class Home : MonoBehaviour
{
    // Pour retourner à l'accueil quand on clicke sur le BTN
    public void RetourAccueil()
    {
        // Désactive la musique principale
        //GameObject camera = GameObject.Find("Main Camera");
        //AudioSource audioPrincipal = camera.GetComponent<AudioSource>();
        //audioPrincipal.enabled = false;

        // Retourne à l'accueil
        SceneManager.LoadScene("Accueil");
    }
}