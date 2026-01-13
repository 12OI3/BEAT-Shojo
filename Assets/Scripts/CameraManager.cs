using System.Collections.Generic;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class CameraManager : MonoBehaviour
{

    #region Parameters

    [Header("Parameters")]
    [SerializeField] private float DefaultWeight = 1;
    [SerializeField] private float DefaultRaidus = 1.5f;
    [SerializeField] private float FullViewWeight = 0.3f;

    #endregion

    #region Usages Resources

    [Header("Usages")]
    public List<Camera> Cameras;

    public CinemachineCamera CinemachineCamera;
    public CinemachineTargetGroup CinemachineTargetGroup;

    #endregion

    void Start()
    {
        
    }

    void Update()
    {

    }

    public void InitLevelCamera() => this.ChangeFullViewAnchorToDefaultWeight(false);
    public void FocusWinner(Transform _loser)
    {

        this.RemoveCinemachineTargetGroup(LevelManager.Instance.FullViewAnchor);
        this.RemoveCinemachineTargetGroup(_loser);
    }

    public void AddCinemachineTargetGroup(Transform _t) => this.AddCinemachineTargetGroup(_t, this.DefaultWeight, this.DefaultRaidus);
    public void AddCinemachineTargetGroup(Transform _t, float _weight, float _raidus) => this.CinemachineTargetGroup.AddMember(_t, _weight, _raidus);
    public void RemoveCinemachineTargetGroup(Transform _t) => this.CinemachineTargetGroup.RemoveMember(_t);
    public int FindCinemachineTargetGroup(Transform _t) => this.CinemachineTargetGroup.FindMember(_t);
    public void RemoveAllCinemachineTargetGroup()
    {

        List<Transform> todo = new();
        foreach (var target in this.CinemachineTargetGroup.Targets)
            todo.Add(target.Object);
        foreach (var target in todo)
            this.RemoveCinemachineTargetGroup(target);
    }
    public void ChangeFullViewAnchorToDefaultWeight(bool _on)
    {

        Transform transform = LevelManager.Instance.FullViewAnchor;
        int index = this.FindCinemachineTargetGroup(transform);
        if (index > -1)
            this.RemoveCinemachineTargetGroup(transform);
        this.AddCinemachineTargetGroup(transform, _on ? this.DefaultWeight : this.FullViewWeight, this.DefaultRaidus);
    }
    
    #region Singleton

    private static CameraManager _instance;
    public static CameraManager Instance
    {
        get
        {
            if(_instance == null)
            {
                _instance = FindFirstObjectByType<CameraManager>();
            }
            return _instance;
        }
    }

    #endregion
}
