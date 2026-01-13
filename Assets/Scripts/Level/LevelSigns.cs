using UnityEngine;

public class LevelSigns : MonoBehaviour
{

    public float DoubleCheckTimer;
    public float DoubleCheckTime = 0.05f;
    public bool IsLevelStatusReset;
    public Animator LeftSign;
    public Animator RightSign;

    void Update()
    {

        if (Mathf.Abs(LevelManager.Instance.LevelResult) >= 1f)
            return;

        float status = LevelManager.Instance.LevelDiff - LevelManager.Instance.LevelResult;

        if (status == 0f)
        {
            this.IsLevelStatusReset = true;
            this.DoubleCheckTimer = 0f;
        }
            
        if (this.IsLevelStatusReset && status < 0f)
        {
            this.DoubleCheckTimer += Time.deltaTime;
            if(this.DoubleCheckTimer > this.DoubleCheckTime)
            {
                this.LeftSign.SetTrigger("Active");
                this.IsLevelStatusReset = false;
            }
        }
        if (this.IsLevelStatusReset && status > 0f)
        {
            this.DoubleCheckTimer += Time.deltaTime;
            if(this.DoubleCheckTimer > this.DoubleCheckTime)
            {
                this.RightSign.SetTrigger("Active");
                this.IsLevelStatusReset = false;
            }
        }
    }
}
