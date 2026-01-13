using System;

[Serializable]
public abstract class PlayerState
{

    protected Player Player;

    public virtual void OnEnter(Player _player) => this.Player = _player;

    public abstract void UpdateState();

    public abstract void OnExit();
}