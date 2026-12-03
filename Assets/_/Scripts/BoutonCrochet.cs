using UnityEngine;

public class BoutonCrochet : MonoBehaviour
{

    public GameObject canvaDisable;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void BouttonCrochetClick()
    {
        canvaDisable.SetActive(false);
        //peut aussi utiliser !canvaDisable.activeInHierarchy
    }
}
