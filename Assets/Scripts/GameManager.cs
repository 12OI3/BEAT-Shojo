using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public AsyncOperation ScenePreloadAsyncOperation;
    public bool IsLevelRunning;
    public string LevelName;

    void Awake()
    {

        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }

    void Start()
    {

        try
        {
            SceneManager.UnloadSceneAsync(this.LevelName);
        }
        catch{}
    }

    void Update()
    {

        if(Input.GetKeyDown(KeyCode.Escape))
            Application.Quit();

        _ = this.TryPreloadScene();
    }

    public async Task TryPreloadScene()
    {
        
        if (this.ScenePreloadAsyncOperation == null)
        {
            this.ScenePreloadAsyncOperation = SceneManager.LoadSceneAsync("Level", LoadSceneMode.Additive);
            while(this.ScenePreloadAsyncOperation.progress < 0.9f)
                await Task.Yield();
            this.ScenePreloadAsyncOperation.allowSceneActivation = false;
        }
    }

    public void StartLevel(Mode _mode)
    {

        if (this.IsLevelRunning)
            return;

        _ = this.GameFlow(_mode);
    }

    public async Task GameFlow(Mode _mode)
    {

        this.IsLevelRunning = true;

        await this.TryPreloadScene();
        this.ScenePreloadAsyncOperation.allowSceneActivation = true;
        while(!this.ScenePreloadAsyncOperation.isDone)
            await Task.Yield();

        int delay = MenuManager.Instance.GetCurrentAnimationTime();
        await Task.Delay(delay);

        await LevelManager.Instance.LevelFlow(_mode);

        _ = SceneManager.UnloadSceneAsync(this.LevelName);

        this.ScenePreloadAsyncOperation = null;

        this.IsLevelRunning = false;
    }
    
    public void QuitGame()
    {
        Application.Quit();
    }

    #region Singleton

    private static GameManager _instance;
    public static GameManager Instance
    {
        get
        {
            if(_instance == null)
            {
                _instance = FindFirstObjectByType<GameManager>();
            }
            return _instance;
        }
    }

    #endregion
}