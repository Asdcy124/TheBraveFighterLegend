using Godot;
using System;
using System.Threading.Tasks;

public partial class 临时 : Node2D
{
    bool is已结束 = false;
    public async void On_野猪_死亡信号()
    {
        await ToSignal(GetTree().CreateTimer(1), SceneTreeTimer.SignalName.Timeout);
        if (GetChildCount() > 0 || is已结束)
            return;
        Game.全局单例.切换场景("res://场景/UI/游戏通过界面.tscn");
        is已结束 = true;
    }
}
