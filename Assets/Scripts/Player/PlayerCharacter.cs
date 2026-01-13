using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Character", menuName = "Player Character")]
public class PlayerCharacter : ScriptableObject
{

    public string Name = "New";
    public string Info = "New Info";
    public string Type = "Speed";
    public string EaseOfUse = "Normal";
    public AudioClip CharacterNameSFX;
    
    [SerializeField] public AnimatorOverrideController Animator;
    [SerializeField] public Sprite Character;
    [SerializeField] public Sprite CharacterUI;
    public int UIDifficulty = 0;
    public int UISpeed = 0;
    public int UIRange = 0;


    [Header("Move Parameters")]
    public float MoveSpeed = 20f;
    public float AirMoveSpeedScale = 0.5f;


    [Header("Jump Parameters")]
    public float JumpForce = 20f;
    public int JumpTime = 12;
    public float Gravity = -0.4f;
    public float FallScale = 5f;
    public int InitJumpForceTime = 3;
    public float InitJumpForceScale = 1.5f;

    [Header("Dash Parameters")]
    public float DashForce = 30f;
    public int DashTime = 12;
    public int DashITime = 12;
    public int DashCooldown = 15;
    public float DashRecoveryScaleDown = 0.2f;
    
    [Header("Skills Parameters")]
    [SerializeField] public PlayerSkill SpecialAttack;
    [SerializeField] public PlayerSkill ForwardSpecialAttack;
    [SerializeField] public PlayerSkill AirSpecialAttack;
}

[Serializable]
public class PlayerSkill
{

    public int StartUp = 6;
    public int Active = 3;
    public int Recovery = 12;
    public string SFX;
    public Vector2 StartRigidbodyVelocity;
    public Vector2 ActiveRigidbodyVelocity;
    public Vector2 RecoveryRigidbodyVelocity;
    [SerializeField] public List<HurtBoxData> HurtBox;
}

[Serializable]
public struct HurtBoxData
{

    public float PosX;
    public float PosY;
    public float ScaleX;
    public float ScaleY;
    public Vector2 Direction;
}