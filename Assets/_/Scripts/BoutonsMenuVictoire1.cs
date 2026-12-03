using UnityEngine;
using UnityEngine.SceneManagement;

public class BoutonsMenuVictoire1 : MonoBehaviour
{
    public string niveau1 = "niveau1";
    public string niveau2 = "niveau2";

    public void ChargerNiveau1()
    {
        SceneManager.LoadScene(niveau1);
    }

    public void ChargerNiveau2()
    {
        SceneManager.LoadScene(niveau2);
    }

    public void Quitter()
    {
        Application.Quit();
    }
}
