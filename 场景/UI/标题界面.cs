using Godot;
using System;

public partial class 标题界面 : Control
{
    public VBoxContainer 选项菜单;
    public Button 新的开始;
    public Button 继续游戏;

    public override void _Ready()
    {
        选项菜单 = GetNode<VBoxContainer>("选项菜单");
        foreach (Button 按钮 in 选项菜单.GetChildren())
            按钮.MouseEntered += 按钮.GrabFocus;

        新的开始 = GetNode<Button>("选项菜单/新的开始");
        新的开始.GrabFocus();
        继续游戏 = GetNode<Button>("选项菜单/继续游戏");
        继续游戏.Disabled = !Game.全局单例.Is存在存档文件();
    }

    public void On_新的开始_Pressed() => Game.全局单例.新的开始();
    public void On_继续游戏_Pressed() => Game.全局单例.加载游戏();
    public void On_关闭游戏_Pressed() => GetTree().Quit();

}
