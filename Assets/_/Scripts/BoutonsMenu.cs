using UnityEngine;
using UnityEngine.SceneManagement;

public class BoutonsMenu : MonoBehaviour
{
    public string niveau1 = "niveau1";
    public string credits = "credits";

    public string menuinstructions = "menuinstructions";

    public void ChargerNiveau1()
    {
        SceneManager.LoadScene(niveau1);
    }

    public void ChargerCredits()
    {
        SceneManager.LoadScene(credits);
    }

    public void ChargerMenuInstructions()
    {
        SceneManager.LoadScene(menuinstructions);
    }

    public void Quitter()
    {
        Application.Quit();
    }
}
