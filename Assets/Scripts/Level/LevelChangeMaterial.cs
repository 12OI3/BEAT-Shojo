using UnityEngine;

public class LevelChangeMaterial: MonoBehaviour
{
    public Material MaterialP;   
    public Material MaterialP1;  
    public Material MaterialS;  
    public Material MaterialS1; 
    private Renderer rend;



    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    void Update(){



        if(LevelManager.Instance.LevelResult >= 0){
            rend.material = MaterialP;
            if(LevelManager.Instance.LevelResult >= 0.975){
                rend.material = MaterialP1;
            }
        }
        if(LevelManager.Instance.LevelResult <= 0){
            rend.material = MaterialS;
            if(LevelManager.Instance.LevelResult <= -0.975){
                rend.material = MaterialS1;
            }
        }


    }



}
