using UnityEngine;
using UnityEngine.UI;

public class StartGame : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Button btn = this.GetComponent<Button>();
        btn.onClick.AddListener(onPressNewLevel);
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void onPressNewLevel()
    {
        Debug.Log("Nappi painettu!");
    }

    public void onCollider2D()
    {
       
    }

}
