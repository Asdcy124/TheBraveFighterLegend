using Godot;
using System;

public partial class 伤害 : RefCounted
{
    public int 伤害量;
    public Node2D 伤害来源;

    public 伤害() { }

    public 伤害(int 伤害量, Node2D 伤害来源)
    {
        this.伤害量 = 伤害量;
        this.伤害来源 = 伤害来源;
    }

}
