using UnityEngine;
using UnityEngine.SceneManagement;

public class ChronoDefaite : MonoBehaviour
{
    public string menuDefaite1 = "menuDefaite1";
    public string menuDefaite2 = "menuDefaite2";
    public string menuDefaite3 = "menuDefaite3";

    public void ChargerDefaite1()
    {
        SceneManager.LoadScene(menuDefaite1);
    }

    public void ChargerDefaite2()
    {
        SceneManager.LoadScene(menuDefaite2);
    }

    public void ChargerDefaite3()
    {
        SceneManager.LoadScene(menuDefaite3);
    }
}
