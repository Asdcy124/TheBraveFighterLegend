using Godot;
using System;

public partial class 游戏场景 : Node2D
{
    public void On_测试传送_BodyEntered(Node2D body)
    {
        if (body is 玩家 player)
        {
            player.GlobalPosition = new Vector2(1950, -450);
        }
    }

    public void 更新玩家位置(Vector2 目标位置)
    {
        GetNode<玩家>("玩家").GlobalPosition = 目标位置;
        GetNode<Camera2D>("玩家/主相机").ResetSmoothing();
        GetNode<Camera2D>("玩家/主相机").ForceUpdateScroll();
    }
}
