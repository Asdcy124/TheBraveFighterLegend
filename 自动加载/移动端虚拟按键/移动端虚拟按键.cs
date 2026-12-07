using Godot;
using System;

public partial class 移动端虚拟按键 : CanvasLayer
{

	public static 移动端虚拟按键 全局单例;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		全局单例 = this;

		Hide();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
