using UnityEngine;
using UnityEngine.SceneManagement;

public class BoutonsMenuVictoire2 : MonoBehaviour
{
    public string niveau3 = "niveau3";
    public string niveau2 = "niveau2";

    public void ChargerNiveau3()
    {
        SceneManager.LoadScene(niveau3);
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
