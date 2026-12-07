using Godot;
using Godot.Collections;
using System;
using System.Linq;

public partial class 游戏场景 : Node2D
{
    public 玩家 玩家;

    public override void _Ready()
    {
        玩家 = GetNode<玩家>("玩家");
        移动端虚拟按键.全局单例.Show();
    }
    public override void _ExitTree()
    {
        移动端虚拟按键.全局单例.Hide();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("ui_cancel"))
            Game.全局单例.回到标题界面();
    }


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

    public Dictionary 转为字典()
    {
        Array<string> 敌人Array = new Array<string>();
        foreach (Node node in GetTree().GetNodesInGroup("敌人"))
            if (node is 敌人 敌人)
            {
                //GD.Print(敌人.Name);
                敌人Array.Add(GetPathTo(敌人));//!!!!!注意是Add()
            }

        return new Dictionary { { "敌人Array", 敌人Array } };
    }

    public void 载入字典(Dictionary 载入的字典)
    {
        Array<string> 敌人Array = 载入的字典["敌人Array"].As<Array<string>>();
        foreach (Node node in GetTree().GetNodesInGroup("敌人"))
            if (node is 敌人 敌人)
                if (!敌人Array.Contains(GetPathTo(敌人)))
                    敌人.QueueFree();
    }
}
