using Godot;
using System;

[GlobalClass]
public partial class 交互 : Area2D
{
    public override void _Ready()
    {
        CollisionLayer = CollisionMask = 0;
        SetCollisionMaskValue(2, true);

        BodyEntered += On_BodyEntered;
        BodyExited += On_BodyExited;
    }

    public void On_BodyEntered(Node2D node)
    {
        if (node is 玩家 玩家)
        {
            if (玩家.状态机.当前状态 == (int)玩家.E_状态.死亡)
                return;
            玩家.当前交互对象 = this;
            玩家.交互按钮.Show();
        }
    }

    public void On_BodyExited(Node2D node)
    {
        if (node is 玩家 玩家)
        {
            玩家.当前交互对象 = null;
            玩家.交互按钮.Hide();
        }
    }

    [Signal] public delegate void 交互触发EventHandler();
    public virtual void 发射交互触发信号()
    {
        GD.Print($"[交互]: {Name}");
        this.EmitSignal(SignalName.交互触发);
    }

}
