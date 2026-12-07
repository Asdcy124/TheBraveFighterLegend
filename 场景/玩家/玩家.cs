using Godot;
using System;

[GlobalClass]
public partial class 玩家 : CharacterBody2D, I_状态机
{
    #region 子节点
    public AnimatedSprite2D 动画精灵;
    public RayCast2D 滑墙手;
    public RayCast2D 滑墙脚;

    public AnimationPlayer 动画播放器;
    /// <summary>
    /// 在不小心掉下平台的0.1秒内, 依旧可以进行跳跃<br/>
    /// 如果 TimeLeft 大于0, 说明还在0.1秒内
    /// </summary>
    public Timer 踏空跳跃计时器;
    /// <summary>
    /// 在即将落地的前0.1秒内按下跳跃时, 在落地后会立马进行跳跃<br/>
    /// 如果 TimeLeft 大于0, 说明还在0.1秒内
    /// </summary>
    public Timer 提前跳跃计时器;

    public 状态机 状态机;

    public 统计信息 统计信息;
    #endregion

    #region 重写Godot方法
    public override void _Ready()
    {
        动画精灵 = GetNode<AnimatedSprite2D>("动画精灵");
        滑墙手 = GetNode<RayCast2D>("动画精灵/滑墙手");
        滑墙脚 = GetNode<RayCast2D>("动画精灵/滑墙脚");

        动画播放器 = GetNode<AnimationPlayer>("动画播放器");
        踏空跳跃计时器 = GetNode<Timer>("踏空跳跃计时器");
        提前跳跃计时器 = GetNode<Timer>("提前跳跃计时器");

        状态机 = GetNode<状态机>("状态机");

        攻击_1 = GetNode<CollisionShape2D>("动画精灵/攻击框/攻击_1");
        攻击_2 = GetNode<CollisionShape2D>("动画精灵/攻击框/攻击_2");
        攻击_3 = GetNode<CollisionShape2D>("动画精灵/攻击框/攻击_3");
        攻击_1.Hide(); 攻击_2.Hide(); 攻击_3.Hide();
        受击无敌时间 = GetNode<Timer>("受击无敌时间");
        受击框 = GetNode<受击框>("动画精灵/受击框");

        统计信息 = Game.全局单例.GetNode<统计信息>("统计信息");

        交互按钮 = GetNode<Button>("CanvasLayer/交互按钮");
        游戏结束界面 = GetNode<游戏结束界面>("CanvasLayer/游戏结束界面");
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("跳跃"))
            提前跳跃计时器.Start();
        if (@event.IsActionReleased("跳跃") && Velocity.Y < -跳跃速度 / 2)
            Velocity = new Vector2(Velocity.X, -跳跃速度 / 2);//将跳跃力缩减一半

        //攻击
        if (@event.IsActionPressed("攻击") && Is能尝试连续攻击)
            Is需要执行连续攻击 = true;

        if (@event.IsActionReleased("交互") && 当前交互对象 is not null)
            当前交互对象.发射交互触发信号();
    }

    #endregion

    #region 移动相关
    [Export] public float 奔跑速度 = 160;
    public float 地面奔跑加速度 = 800;
    public float 空中奔跑加速度 = 1600;
    [Export] public float 跳跃速度 = 320;
    [Export] public Vector2 蹬墙跳速度 = new Vector2(380, 250);

    public void 移动(double delta, Vector2 重力)
    {
        #region 移动
        Vector2 速度矢量 = Velocity;

        //重力
        速度矢量 += 重力 * (float)delta;
        //移动
        float 左右移动 = Input.GetAxis("移动_左", "移动_右");
        // if (左右移动 < 0) 左右移动 = -1;
        // else if (左右移动 > 0) 左右移动 = 1;
        float 奔跑加速度 = IsOnFloor() ? 地面奔跑加速度 : 空中奔跑加速度;
        速度矢量.X = (float)Mathf.MoveToward(速度矢量.X, 左右移动 * 奔跑速度, 奔跑加速度 * delta);

        Velocity = 速度矢量;
        MoveAndSlide();
        #endregion

        #region 动画
        //翻转
        if (左右移动 != 0)
            动画精灵.Scale = new Vector2(左右移动 < 0 ? -1 : 1, 动画精灵.Scale.Y);
        #endregion
    }
    public void 站立(double delta, Vector2 重力)
    {
        Vector2 速度矢量 = Velocity;

        //重力
        速度矢量 += 重力 * (float)delta;
        //移动
        速度矢量.X = (float)Mathf.MoveToward(速度矢量.X, 0, 空中奔跑加速度 * delta);

        Velocity = 速度矢量;
        MoveAndSlide();
    }

    public void 滑铲(double delta)
    {
        Velocity = Velocity with
        {
            X = 动画精灵.Scale.X * 256,
            Y = Velocity.Y + GetGravity().Y * (float)delta
        };
        MoveAndSlide();
    }

    #endregion

    #region 状态机
    public enum E_状态
    {
        空闲, 奔跑,
        跳跃上升, 跳跃下落, 跳跃着陆,
        滑墙, 蹬墙跳,

        攻击_1, 攻击_2, 攻击_3,
        受击, 死亡,
        滑铲开始, 滑铲中, 滑铲结束
    }

    public E_状态[] 站在地面上的状态s =
        { E_状态.空闲, E_状态.奔跑, E_状态.跳跃着陆, E_状态.攻击_1, E_状态.攻击_2, E_状态.攻击_3 };
    private bool Is切换状态后第一帧 = false;

    public bool Is可以进入滑墙状态() => IsOnWall() && 滑墙手.IsColliding() && 滑墙脚.IsColliding();

    public void 切换状态(int 当前状态, int 下一个状态)
    {
        //即将从 非地面状态 切换到 地面状态
        if (!站在地面上的状态s.Contains((E_状态)当前状态) && 站在地面上的状态s.Contains((E_状态)下一个状态))
            踏空跳跃计时器.Stop();

        switch ((E_状态)当前状态)
        {
            case E_状态.跳跃上升:
            case E_状态.跳跃下落:
                动画精灵.Position = new Vector2(0, -28);
                break;

            case E_状态.滑墙:
                动画精灵.FlipH = false;
                动画精灵.Position = new Vector2(0, -28);
                滑墙手.Position = new Vector2(0, 2);
                滑墙手.TargetPosition = new Vector2(8, 0);
                滑墙脚.Position = new Vector2(0, 22);
                滑墙脚.TargetPosition = new Vector2(8, 0);
                break;

            case E_状态.蹬墙跳:
                Engine.TimeScale = 1;
                break;

            case E_状态.攻击_1:
                攻击_1.Disabled = true; 攻击_1.Hide();
                break;
            case E_状态.攻击_2:
                攻击_2.Disabled = true; 攻击_2.Hide();
                break;
            case E_状态.攻击_3:
                攻击_3.Disabled = true; 攻击_3.Hide();
                动画精灵.Position = new Vector2(0, -28);
                break;
        }

        switch ((E_状态)下一个状态)
        {
            case E_状态.空闲:
                动画播放器.Play("空闲");
                break;
            case E_状态.奔跑:
                动画播放器.Play("奔跑");
                break;

            case E_状态.跳跃上升:
                动画播放器.Play("跳跃上升");
                float y = Input.IsActionPressed("跳跃") ? -跳跃速度 : -跳跃速度 / 2;//如果提前跳的按键时间太短, 就缩减跳跃力
                Velocity = new Vector2(Velocity.X, y);
                踏空跳跃计时器.Stop();
                提前跳跃计时器.Stop();
                break;
            case E_状态.跳跃下落:
                动画播放器.Play("跳跃下落");
                if (站在地面上的状态s.Contains((E_状态)当前状态))
                    踏空跳跃计时器.Start();
                break;
            case E_状态.跳跃着陆:
                动画播放器.Play("跳跃着陆");
                break;

            case E_状态.滑墙:
                动画播放器.Play("滑墙");
                动画精灵.Position = new Vector2(6 * GetWallNormal().X, -24);
                Velocity = new Vector2(Velocity.X, Velocity.Y / 5);
                break;
            case E_状态.蹬墙跳:
                //类似跳跃
                动画播放器.Play("跳跃上升");
                float x = 蹬墙跳速度.X * GetWallNormal().X;
                y = -蹬墙跳速度.Y;//这里就对玩家友好些
                Velocity = new Vector2(x, y);
                提前跳跃计时器.Stop();
                Engine.TimeScale = 0.5;
                break;

            case E_状态.攻击_1:
                动画播放器.Play("攻击_1");
                Is需要执行连续攻击 = false;
                break;
            case E_状态.攻击_2:
                动画播放器.Play("攻击_2");
                Is需要执行连续攻击 = false;
                break;
            case E_状态.攻击_3:
                动画播放器.Play("攻击_3");
                Is需要执行连续攻击 = false;
                动画精灵.Position = new Vector2(8 * 动画精灵.Scale.X, -28);
                break;

            case E_状态.受击:
                动画播放器.Play("受击");
                统计信息.当前生命值 -= 待处理的伤害.伤害量;
                Vector2 击退方向 = 待处理的伤害.伤害来源.GlobalPosition.DirectionTo(GlobalPosition);
                Velocity = 击退方向 * 受击击退力度;//造成击退
                待处理的伤害 = null;
                break;
            case E_状态.死亡:
                剩余无敌时间 = 0;
                受击无敌时间.Stop();
                动画播放器.Play("死亡");

                当前交互对象 = null;
                交互按钮.Hide();
                break;

            case E_状态.滑铲开始:
                动画播放器.Play("滑铲开始");
                开启无敌时间(1);
                break;
            case E_状态.滑铲中:
                动画播放器.Play("滑铲中");
                break;
            case E_状态.滑铲结束:
                动画播放器.Play("滑铲结束");
                break;
        }

        动画精灵.Animation = 动画播放器.CurrentAnimation;
        动画精灵.Play();
        Is切换状态后第一帧 = true;
    }

    public int 获取下一个状态(int 当前状态)
    {
        #region 优先处理
        if (统计信息.当前生命值 <= 0) return (int)E_状态.死亡;
        else if (当前状态 == (int)E_状态.受击 && 状态机.当前状态持续时间 > 1)
            return (int)E_状态.空闲;
        else if (待处理的伤害 is not null) return (int)E_状态.受击;

        bool is能跳跃 = IsOnFloor() || 踏空跳跃计时器.TimeLeft > 0;
        bool is需要跳跃 = is能跳跃 && 提前跳跃计时器.TimeLeft > 0;
        if (is需要跳跃)
            return (int)E_状态.跳跃上升;
        else if (站在地面上的状态s.Contains((E_状态)当前状态) && !IsOnFloor())
            return (int)E_状态.跳跃下落;

        float 左右移动 = Input.GetAxis("移动_左", "移动_右");
        bool is奔跑 = 左右移动 != 0 || Velocity.X != 0;
        #endregion

        switch ((E_状态)当前状态)
        {
            case E_状态.空闲:
                if (Input.IsActionJustPressed("攻击"))
                    return (int)E_状态.攻击_1;
                else if (Input.IsActionJustPressed("滑铲"))
                    return (int)E_状态.滑铲开始;
                else if (is奔跑)
                    return (int)E_状态.奔跑;
                break;

            case E_状态.奔跑:
                if (Input.IsActionJustPressed("攻击"))
                    return (int)E_状态.攻击_1;
                else if (Input.IsActionJustPressed("滑铲"))
                    return (int)E_状态.滑铲开始;
                else if (!is奔跑)
                    return (int)E_状态.空闲;
                break;

            case E_状态.跳跃上升:
                if (Velocity.Y > 0)
                    return (int)E_状态.跳跃下落;
                break;

            case E_状态.跳跃下落:
                if (IsOnFloor())
                    return (int)(Velocity.X == 0 ? E_状态.跳跃着陆 : E_状态.奔跑);
                if (Is可以进入滑墙状态())
                    return (int)E_状态.滑墙;
                break;

            case E_状态.跳跃着陆:
                if (is奔跑)
                    return (int)E_状态.奔跑;
                if (!动画精灵.IsPlaying())
                    return (int)E_状态.空闲;
                break;

            case E_状态.滑墙:
                if (提前跳跃计时器.TimeLeft > 0 && !Is切换状态后第一帧)
                    return (int)E_状态.蹬墙跳;
                else if (IsOnFloor())
                    return (int)E_状态.空闲;
                else if (!IsOnWall())
                    return (int)E_状态.跳跃下落;
                break;

            case E_状态.蹬墙跳:
                if (!Is切换状态后第一帧 && Is可以进入滑墙状态())
                    return (int)E_状态.滑墙;
                else if (Velocity.Y >= 0)
                    return (int)E_状态.跳跃下落;
                break;

            case E_状态.攻击_1:
                if (!动画精灵.IsPlaying())
                    return Is需要执行连续攻击 ? (int)E_状态.攻击_2 : (int)E_状态.空闲;
                break;
            case E_状态.攻击_2:
                if (!动画精灵.IsPlaying())
                    return Is需要执行连续攻击 ? (int)E_状态.攻击_3 : (int)E_状态.空闲;
                break;
            case E_状态.攻击_3:
                if (!动画精灵.IsPlaying())
                    return (int)E_状态.空闲;
                break;

            case E_状态.受击:
                if (!动画播放器.IsPlaying())
                    return (int)E_状态.空闲;
                break;

            case E_状态.滑铲开始:
                if (!动画播放器.IsPlaying())
                    return (int)E_状态.滑铲中;
                break;
            case E_状态.滑铲中:
                if (状态机.当前状态持续时间 > 0.5 || IsOnWall())
                    return (int)E_状态.滑铲结束;
                break;
            case E_状态.滑铲结束:
                if (!动画播放器.IsPlaying())
                    return (int)E_状态.空闲;
                break;

        }

        return 当前状态;
    }

    public void 状态机_PhysicsProcess(int 当前状态, double delta)
    {
        if (剩余无敌时间 > 0) 剩余无敌时间 -= delta;
        if (受击无敌时间.TimeLeft > 0)
            动画精灵.Modulate = 动画精灵.Modulate with
            { A = Mathf.Sin((float)Time.GetTicksMsec() / 20f) * 0.5f + 0.5f };
        else 动画精灵.Modulate = 动画精灵.Modulate with { A = 1 };

        switch ((E_状态)当前状态)
        {
            case E_状态.空闲:
                移动(delta, GetGravity());
                break;

            case E_状态.奔跑:
                移动(delta, GetGravity());
                break;

            case E_状态.跳跃上升:
                移动(delta, Is切换状态后第一帧 ? Vector2.Zero : GetGravity());
                break;

            case E_状态.跳跃下落:
                移动(delta, GetGravity());
                break;

            case E_状态.跳跃着陆:
                站立(delta, GetGravity());
                break;

            case E_状态.滑墙:
                移动(delta, GetGravity() / 3);
                动画精灵.Scale = new Vector2(GetWallNormal().X, 动画精灵.Scale.Y);
                break;

            case E_状态.蹬墙跳:
                if (状态机.当前状态持续时间 < 0.1)
                {
                    站立(delta, Is切换状态后第一帧 ? Vector2.Zero : GetGravity());
                    动画精灵.Scale = new Vector2(GetWallNormal().X, 动画精灵.Scale.Y);
                }
                else
                    移动(delta, GetGravity());
                break;

            case E_状态.攻击_1:
            case E_状态.攻击_2:
            case E_状态.攻击_3:
                站立(delta, GetGravity());
                break;

            case E_状态.受击:
            case E_状态.死亡:
                站立(delta, GetGravity());
                break;

            case E_状态.滑铲开始:
            case E_状态.滑铲中:
                滑铲(delta);
                break;
            case E_状态.滑铲结束:
                站立(delta, GetGravity());
                break;

        }

        Is切换状态后第一帧 = false;
    }

    #endregion

    #region 攻击
    /// <summary>
    /// 玩家是否能通过按键触发连续攻击, 用于可控的多段攻击<para/>
    /// 
    /// <c>
    /// true: 后续有连续攻击,可触发<br/>
    /// false: 后续没有连续攻击 或 触发时机已过
    /// </c>
    /// </summary>
    [ExportGroup("攻击")]
    [Export] public bool Is能尝试连续攻击 = false;
    /// <summary>
    /// true: 给定条件以满足, 程序将自动切换到下一段攻击中
    /// </summary>
    public bool Is需要执行连续攻击 = false;

    public CollisionShape2D 攻击_1, 攻击_2, 攻击_3;

    public 伤害 待处理的伤害;
    public int 受击击退力度 = 520;
    public Timer 受击无敌时间;
    public 受击框 受击框;
    public void On_受击框_受击(Node2D 攻击者)
    {
        待处理的伤害 = new 伤害(1, 攻击者);
        受击无敌时间.Start();
        受击框.SetDeferred(Area2D.PropertyName.Monitorable, false);
        受击框.Hide();
    }
    public void On_受击无敌时间_Timeout()
    {
        if (剩余无敌时间 > 0)
            return;

        受击框.Monitorable = true;
        受击框.Show();
    }

    public double 剩余无敌时间
    {
        get;
        set
        {
            field = Math.Max(0, value);
            if (field == 0)
            {
                if (受击无敌时间.TimeLeft > 0)
                    return;
                受击框.Show();
                受击框.Monitorable = true;
            }
        }
    }
    public void 开启无敌时间(double 持续时间)
    {
        剩余无敌时间 = Math.Max(剩余无敌时间, 持续时间);
        受击框.Hide();
        受击框.Monitorable = false;
    }

    public void 死亡()
    {
        剩余无敌时间 = 0;
        受击无敌时间.Stop();
        受击框.Monitorable = false;
        受击框.Hide();
        GD.Print("啊~ 我死了~");

        移动端虚拟按键.全局单例.Hide();
        游戏结束界面.显示游戏结束界面();
    }
    #endregion

    #region 交互
    public 交互 当前交互对象;
    public Button 交互按钮;
    public void On_交互按钮_ButtonUp() => 当前交互对象?.发射交互触发信号();

    public 游戏结束界面 游戏结束界面;
    #endregion

}
// 经过第11集的石山洗礼之后, 代码已然不能用臃肿来形容