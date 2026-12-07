using Godot;
using System;

public partial class 游戏结束界面 : Control
{
    public AnimationPlayer 动画播放器;

    public override void _Ready()
    {
        动画播放器 = GetNode<AnimationPlayer>("动画播放器");

        Hide();
        SetProcessInput(false);
    }


    public override void _Input(InputEvent @event)
    {
        GetWindow().SetInputAsHandled();
        if (动画播放器.IsPlaying())
            return;

        if (@event is InputEventKey ||
            @event is InputEventMouseButton ||
            @event is InputEventJoypadButton)
        {
            if (@event.IsPressed() && !@event.IsEcho())
            {
                if (Game.全局单例.Is存在存档文件())
                    Game.全局单例.加载游戏();
                else Game.全局单例.回到标题界面();
            }
        }
    }

    public void 显示游戏结束界面()
    {
        Show();
        SetProcessInput(true);
        动画播放器.Play("进入");
    }

}
