using UnityEngine;

public class BoutonInstruOuvrir : MonoBehaviour
{

    public GameObject ouvrirInstru;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ouvrirInstruClick()
    {
        ouvrirInstru.SetActive(true);
    }
}
