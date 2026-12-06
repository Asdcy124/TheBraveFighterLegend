using Godot;
using System;

public partial class 状态面板 : HBoxContainer
{
    [Export] public 统计信息 统计信息;
    [Export] public bool Is需要显示头像 = true;
    public TextureProgressBar 血条;
    public TextureProgressBar 渐变血条;
    public override void _Ready()
    {
        if (统计信息 is null) 统计信息 = Game.全局单例.GetNode<统计信息>("统计信息");
        if (!Is需要显示头像) GetNode<Control>("头像框").Hide();

        血条 = GetNode<TextureProgressBar>("血条");
        渐变血条 = GetNode<TextureProgressBar>("血条/渐变血条");

        统计信息.生命值发生变化 += 更新生命值;
        更新生命值();
    }

    public override void _ExitTree()
    {
        统计信息.生命值发生变化 -= 更新生命值;
    }

    public void 更新生命值()
    {
        float 百分比 = 统计信息.当前生命值 / (float)统计信息.最大生命值;
        血条.Value = 百分比;

        CreateTween().TweenProperty(渐变血条, "value", 百分比, 0.5);
    }

}
