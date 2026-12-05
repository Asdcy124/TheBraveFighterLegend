using Godot;
using System;
using System.Threading.Tasks;

public partial class Game : Node
{
    public static Game 全局单例
    {
        get;
        set
        {
            if (field is not null)
                return;

            field = value;
        }
    }

    public ColorRect 转场黑幕;

    public override void _Ready()
    {
        全局单例 = this;
        转场黑幕 = GetNode<ColorRect>("CanvasLayer/转场黑幕");
        转场黑幕.Color = 转场黑幕.Color with { A = 0 };
    }


    public async void 切换场景(string 路径, string 切入点)
    {
        var 场景树 = GetTree();

        场景树.Paused = true;

        var 补间动画 = CreateTween();
        补间动画.SetPauseMode(Tween.TweenPauseMode.Process);
        补间动画.TweenProperty(转场黑幕, "color:a", 1, 1);
        await ToSignal(补间动画, Tween.SignalName.Finished);

        场景树.ChangeSceneToFile(路径);

        await ToSignal(场景树, SceneTree.SignalName.TreeChanged);
        foreach (Node2D node in 场景树.GetNodesInGroup("切入点"))
            if (node.Name == 切入点)
                if (场景树.CurrentScene is 游戏场景 游戏场景)
                {
                    游戏场景.更新玩家位置(node.GlobalPosition);
                    break;
                }

        场景树.Paused = false;
        补间动画 = CreateTween();
        补间动画.TweenProperty(转场黑幕, "color:a", 0, 1);
    }



}
