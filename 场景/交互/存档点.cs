using Godot;
using System;

[GlobalClass]
public partial class 存档点 : 交互
{
    public AnimationPlayer 动画播放器;

    public override void _Ready()
    {
        base._Ready();
        动画播放器 = GetNode<AnimationPlayer>("动画播放器");
    }

    public override void 发射交互触发信号()
    {
        base.发射交互触发信号();

        动画播放器.Play("开启");
        Game.全局单例.保存游戏();
    }


}
