using System.Security.Principal;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BoutonsMenuVictoire3 : MonoBehaviour
{
    public string niveau3 = "niveau3";
    public string menuPrincipal = "menuPrincipal";

    public void ChargerNiveau3()
    {
        SceneManager.LoadScene(niveau3);
    }

    public void ChargerMenuPrincipal()
    {
        SceneManager.LoadScene(menuPrincipal);
    }

    public void Quitter()
    {
        Application.Quit();
    }
}
