using Godot;
using System;

[GlobalClass]
public partial class 传送器 : 交互
{
    [Export(PropertyHint.File, "*.tscn")] public string 目标场景路径;
    [Export] public string 目标切入点;

    public override void 发射交互触发信号()
    {
        base.发射交互触发信号();
        Game.全局单例.切换场景(目标场景路径, 目标切入点);
    }

}
