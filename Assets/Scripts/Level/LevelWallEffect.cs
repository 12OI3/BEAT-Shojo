using UnityEngine;

public class LevelWallEffect : MonoBehaviour
{

    public GameObject Walls;

    void Update()   
    {
        float status = LevelManager.Instance.LevelDiff - LevelManager.Instance.LevelResult;
        this.Walls.SetActive(status == 0);
    }
}
