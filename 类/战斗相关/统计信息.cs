using Godot;
using System;

[GlobalClass]
public partial class 统计信息 : Node
{
    [Export] public int 最大生命值;
    public int 当前生命值
    {
        get;
        set => field = Math.Clamp(value, 0, 最大生命值);
    }


    public override void _Ready()
    {
        当前生命值 = 最大生命值;
    }


}
