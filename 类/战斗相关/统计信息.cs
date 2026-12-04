using Godot;
using System;

[GlobalClass]
public partial class 统计信息 : Node
{
    [Signal] public delegate void 生命值发生变化EventHandler();
    [Export] public int 最大生命值;
    public int 当前生命值
    {
        get;
        set
        {
            if (field == Math.Clamp(value, 0, 最大生命值))//生命值无需改变
                return;
            field = Math.Clamp(value, 0, 最大生命值);
            this.EmitSignal(SignalName.生命值发生变化);
        }
    }


    public override void _Ready()
    {
        当前生命值 = 最大生命值;
    }


}
