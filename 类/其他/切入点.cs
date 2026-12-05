using Godot;
using System;

[GlobalClass]
public partial class 切入点 : Marker2D
{
    public override void _Ready()
    {
        AddToGroup("切入点");
    }

}
