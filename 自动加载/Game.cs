using Godot;
using Godot.Collections;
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

    public 统计信息 统计信息;
    public ColorRect 转场黑幕;
    /// <summary>
    /// 通过场景名 访问 不同场景中 存储的信息<para/>
    /// 
    /// <c>
    /// 结构速览: <br/>
    /// 游戏场景状态
    /// {
    ///     场景名 : 
    ///     {
    ///         "敌人Array" : []
    ///     }
    /// }
    /// </c>
    /// </summary>
    public Dictionary<string, Dictionary> 游戏场景状态 = new Dictionary<string, Dictionary>();

    public override void _Ready()
    {
        全局单例 = this;

        统计信息 = GetNode<统计信息>("统计信息");
        转场黑幕 = GetNode<ColorRect>("CanvasLayer/转场黑幕");
        转场黑幕.Color = 转场黑幕.Color with { A = 0 };
    }

    public async void 切换场景(string 路径)
    {
        var 场景树 = GetTree();
        场景树.Paused = true;

        var 补间动画 = CreateTween();
        补间动画.SetPauseMode(Tween.TweenPauseMode.Process);
        补间动画.TweenProperty(转场黑幕, "color:a", 1, 1);
        await ToSignal(补间动画, Tween.SignalName.Finished);

        string 旧场景名称 = 场景树.CurrentScene.SceneFilePath.GetFile().GetBaseName();
        游戏场景状态[旧场景名称] = (场景树.CurrentScene as 游戏场景)?.转为字典();

        场景树.ChangeSceneToFile(路径);
        await ToSignal(场景树, SceneTree.SignalName.TreeChanged);

        string 新场景名称 = 场景树.CurrentScene.SceneFilePath.GetFile().GetBaseName();
        if (游戏场景状态.ContainsKey(新场景名称))
            (场景树.CurrentScene as 游戏场景).载入字典(游戏场景状态[新场景名称]);

        场景树.Paused = false;
        补间动画 = CreateTween();
        补间动画.TweenProperty(转场黑幕, "color:a", 0, 1);
    }


    public async void 切换场景(string 路径, string 切入点)
    {
        var 场景树 = GetTree();
        场景树.Paused = true;

        var 补间动画 = CreateTween();
        补间动画.SetPauseMode(Tween.TweenPauseMode.Process);
        补间动画.TweenProperty(转场黑幕, "color:a", 1, 1);
        await ToSignal(补间动画, Tween.SignalName.Finished);

        string 旧场景名称 = 场景树.CurrentScene.SceneFilePath.GetFile().GetBaseName();
        游戏场景状态[旧场景名称] = (场景树.CurrentScene as 游戏场景)?.转为字典();

        场景树.ChangeSceneToFile(路径);
        await ToSignal(场景树, SceneTree.SignalName.TreeChanged);
        foreach (Node2D node in 场景树.GetNodesInGroup("切入点"))
            if (node.Name == 切入点)
                if (场景树.CurrentScene is 游戏场景 游戏场景)
                {
                    游戏场景.更新玩家位置(node.GlobalPosition);
                    break;
                }

        string 新场景名称 = 场景树.CurrentScene.SceneFilePath.GetFile().GetBaseName();
        if (游戏场景状态.ContainsKey(新场景名称))
            (场景树.CurrentScene as 游戏场景).载入字典(游戏场景状态[新场景名称]);

        场景树.Paused = false;
        补间动画 = CreateTween();
        补间动画.TweenProperty(转场黑幕, "color:a", 0, 1);
    }

    public async void 切换场景(string 路径, float x, float y)
    {
        var 场景树 = GetTree();
        场景树.Paused = true;

        var 补间动画 = CreateTween();
        补间动画.SetPauseMode(Tween.TweenPauseMode.Process);
        补间动画.TweenProperty(转场黑幕, "color:a", 1, 1);
        await ToSignal(补间动画, Tween.SignalName.Finished);

        string 旧场景名称 = 场景树.CurrentScene.SceneFilePath.GetFile().GetBaseName();
        游戏场景状态[旧场景名称] = (场景树.CurrentScene as 游戏场景)?.转为字典();

        场景树.ChangeSceneToFile(路径);
        await ToSignal(场景树, SceneTree.SignalName.TreeChanged);
        (场景树.CurrentScene as 游戏场景).更新玩家位置(new Vector2(x, y));

        string 新场景名称 = 场景树.CurrentScene.SceneFilePath.GetFile().GetBaseName();
        if (游戏场景状态.ContainsKey(新场景名称))
            (场景树.CurrentScene as 游戏场景).载入字典(游戏场景状态[新场景名称]);

        场景树.Paused = false;
        补间动画 = CreateTween();
        补间动画.TweenProperty(转场黑幕, "color:a", 0, 1);
    }

    #region 存档
    public string 存档文件的路径 = "user://数据.sav";
    public void 保存游戏()
    {
        游戏场景 当前场景 = GetTree().CurrentScene as 游戏场景;
        var 当前场景名称 = 当前场景.SceneFilePath.GetFile().GetBaseName();
        游戏场景状态[当前场景名称] = 当前场景.转为字典();

        Vector2 玩家位置 = 当前场景.玩家.GlobalPosition;

        Dictionary 数据 = new Dictionary
        {
            {"游戏场景状态",游戏场景状态},
            {"统计信息",统计信息.转为字典()},
            {"场景路径",当前场景.SceneFilePath},
            {"玩家位置",new Dictionary{{"X",玩家位置.X},{"Y",玩家位置.Y}}}
        };
        var json = Json.Stringify(数据);
        GD.Print(json);
        using FileAccess file = FileAccess.Open(存档文件的路径, FileAccess.ModeFlags.Write);
        if (file is null)
        {
            GD.Print($"[文件无法打开]: {存档文件的路径}");
            return;
        }
        file.StoreString(json);
    }

    public void 加载游戏()
    {
        using var file = FileAccess.Open(存档文件的路径, FileAccess.ModeFlags.Read);
        if (file is null)
        {
            GD.Print($"[文件无法打开]: {存档文件的路径}");
            return;
        }
        var json = file.GetAsText();

        Dictionary 数据 = (Dictionary)Json.ParseString(json);
        游戏场景状态 = (Dictionary<string, Dictionary>)数据["游戏场景状态"];
        统计信息.载入字典((Dictionary)数据["统计信息"]);
        Dictionary 玩家位置 = (Dictionary)数据["玩家位置"];
        切换场景((string)数据["场景路径"], (float)玩家位置["X"], (float)玩家位置["Y"]);
    }

    public void 新的开始()
    {
        GetTree().ChangeSceneToFile("res://场景/游戏场景/游戏场景.tscn");
        统计信息.当前生命值 = 统计信息.最大生命值;
    }

    public void 回到标题界面()
    {
        GetTree().ChangeSceneToFile("res://场景/UI/标题界面.tscn");
    }

    public bool Is存在存档文件() => FileAccess.FileExists(存档文件的路径);
    #endregion



}
