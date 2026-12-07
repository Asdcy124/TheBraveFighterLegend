using Godot;
using System;

public partial class 游戏通过界面 : Control
{
    public Label 文本;
    public override void _Ready()
    {
        文本 = GetNode<Label>("文本");

        显示行(0);
    }

    public override void _Input(InputEvent @event)
    {
        if (补间动画.IsRunning())
            return;

        if (@event is InputEventKey ||
            @event is InputEventMouseButton ||
            @event is InputEventJoypadButton)
        {
            if (@event.IsPressed() && !@event.IsEcho())
            {
                if (对话内容索引 + 1 < 对话内容.Length)
                    显示行(对话内容索引 + 1);
                else Game.全局单例.回到标题界面();
            }
        }
    }

    string[] 对话内容 = { "大魔王们终于被打败了", "森林恢复了往日的宁静", "但这一切值得吗?" };
    int 对话内容索引 = -1;
    Tween 补间动画;

    public void 显示行(int 索引)
    {
        对话内容索引 = 索引;
        补间动画 = CreateTween();
        补间动画.SetEase(Tween.EaseType.InOut).SetTrans(Tween.TransitionType.Sine);

        if (索引 > 0)
            补间动画.TweenProperty(文本, "modulate:a", 0, 1);
        else 文本.Modulate = 文本.Modulate with { A = 0 };

        补间动画.TweenCallback(Callable.From(() => 文本.SetText(对话内容[索引])));
        补间动画.TweenProperty(文本, "modulate:a", 1, 1);
    }

}
