using UnityEngine;

public class LevelResultSign : MonoBehaviour
{

    public GameObject Player1Win;
    public GameObject Player2Win;
    
    void Update()
    {

        if (LevelManager.Instance.LevelResult == 1f)
        {
            this.Player1Win.SetActive(true);
        }
        else if (LevelManager.Instance.LevelResult == -1f)
        {
            this.Player2Win.SetActive(true);
        }
    }
}
