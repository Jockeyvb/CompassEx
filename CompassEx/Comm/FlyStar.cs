// // Copyright (c) 2026 [Jockeyvb]. All rights reserved.
// // 
// // This file is part of [CompassEx].
// // [CompassEx] is free software: you can redistribute it and/or modify
// // it under the terms of the GNU Affero General Public License as published by
// // the Free Software Foundation, either version 3 of the License, or
// // (at your option) any later version.
// //
// // For commercial use, you must obtain a commercial license from the author.
// // Contact: [Jockeyvb@gmail.com/微信:Jockeyvb1]
//


using CompassEx.Gua;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using tyme.culture;
using tyme.lunar;

namespace CompassEx.Comm;


/// <summary>
/// 九宫飞星排盘类型
/// </summary>
public enum FlyStarMapType
{
    /// <summary>
    /// 无
    /// </summary>
    [Description("无")]
    None = 0,
    /// <summary>
    /// 紫白飞宫
    /// </summary>
    [Description("紫白飞宫盘")]
    SingleFlyStar = 1,

    /// <summary>
    /// 玄空飞星（罗盘）
    /// </summary>
    [Description("玄空飞星盘")]
    CompassFlyStar = 2


}

public struct FlyStarAreaCompass
{
    /// <summary>
    /// 罗盘显示的文本
    /// </summary>
    [JsonIgnore]
    public string FlyStarCompassText { get => this.DownGuaArea.FlyStarCompassText; }


    /// <summary>
    /// 获得24山对应的九宫飞星数据（包括下卦与替卦）
    /// </summary>
    /// <param name="FateNumber">要获得的元运</param>
    /// <returns></returns>
    public static Dictionary<CompassRangEX, FlyStarAreaCompass> GetAllFlayStarAreaCompassByCHill(int FateNumber = 0)
    {
        Dictionary<CompassRangEX, FlyStarAreaCompass> dc = new();

        foreach (var kv in C3YEx.C3YCHills)
        {
            double ToAngle = (kv.Key.MidAngle() + 180) % 360; //因为是入参数为向24山为坐，所以反转


            var fsa = FlyStar.GetFlyStarArea(ToAngle, FateNumber);
            ToAngle = (kv.Key.Start + 0.1 + 180) % 360; ; //替卦
            var rfsa = FlyStar.GetFlyStarArea(ToAngle, FateNumber);
            dc.Add(kv.Key, new FlyStarAreaCompass(fsa, rfsa));

        }

        return dc;
    }

    /// <summary>
    /// 画罗盘对像数据获得方法(初始化或反序列化时调用）
    /// </summary>
    /// <returns></returns>
    public string[] GetDrawCompassObjValue()
    {
        return this.DownGuaArea.FlyStarAreaTexts;
    }

    //public string Text { get =>  ); }


    /// <summary>
    /// 罗盘当前度数动态调用返回（下卦与替卦的数据）
    /// </summary>
    /// <param name="ToAngle"></param>
    /// <param name="CompatibleDegree"></param>
    /// <returns></returns>
    public string[] GetDrawCompassObjValueByAngle(double ToAngle, double CompatibleDegree = 3)
    {
        bool IsReplace = FlyStar.IsReplaceGua(ToAngle, CompatibleDegree);
        if (!IsReplace)
        {
            return this.DownGuaArea.FlyStarAreaTexts;
        }
        else
        {
            return this.ReplaceGuaArea.FlyStarAreaTexts;
        }


    }
    [JsonIgnore]
    public readonly FlyStarArea DownGuaArea { get; init; }

    [JsonIgnore]
    public readonly FlyStarArea ReplaceGuaArea { get; init; }

    /// <summary>
    /// 坐山（下卦与替卦一至）
    /// </summary>
    [JsonIgnore]
    public CHill Chill { get => DownGuaArea.CHill; }

    /// <summary>
    /// 向山（下卦与替卦一至）
    /// </summary>
    [JsonIgnore]
    public CHill ToHill { get => DownGuaArea.ToHill; }
    public FlyStarAreaCompass(FlyStarArea downGuaArea, FlyStarArea replaceGuaArea)
    {
        this.DownGuaArea = downGuaArea;
        this.ReplaceGuaArea = replaceGuaArea;
    }


}


/// <summary>
/// 飞星九宫结构
/// </summary>
public struct FlyStarArea
{
    private string _flyStarCompassText;

    /// <summary>
    /// 罗盘格式
    /// </summary>
    [JsonIgnore]
    public string FlyStarCompassText
    {
        get
        {
            if (string.IsNullOrWhiteSpace(_flyStarCompassText))
            {
                string[] Fate = new string[9];
                string[] HT = new string[9];
                for (int i = 0; i < this.FlyStarAreaTexts.Length; i++)
                {
                    var sd = FlyStarAreaTexts[i].Split('\n');
                    Fate[i] = sd[0]; //运星
                    HT[i] = sd[1];

                }
                string sp1 = " ";
                string sp2 = "  ";
                string sT = Fate[0] + sp2 + Fate[1] + sp2 + Fate[2] + "\n";
                sT += HT[0] + sp1 + HT[1] + sp1 + HT[2] + "\n";

                sT += Fate[3] + sp2 + Fate[4] + sp2 + Fate[5] + "\n";
                sT += HT[3] + sp1 + HT[4] + sp1 + HT[5] + "\n";
                sT += Fate[6] + sp2 + Fate[7] + sp2 + Fate[8] + "\n";
                sT += HT[6] + sp1 + HT[7] + sp1 + HT[8];
                _flyStarCompassText = sT;
            }

            return _flyStarCompassText;


        }
    }

    [JsonIgnore]
    private string[] _flyStarAreaTexts = default!;


    /// <summary>
    /// 各个宫位的文字
    /// </summary>
    [JsonIgnore]
    public string[] FlyStarAreaTexts
    {
        get
        {
            if (_flyStarAreaTexts == null)
            {
                _flyStarAreaTexts = this.FlyStarCells.Select(x => x.FlyStarAreaText).ToArray();
            }
            return _flyStarAreaTexts;
        }
    }

    /// <summary>
    /// 是否为替卦
    /// </summary>
    public readonly bool IsReplaceGua { get; init; }

    /// <summary>
    /// 向角度
    /// </summary>
    public readonly double ToAngle { get; init; }



    /// <summary>
    /// 坐山宫索引
    /// </summary>
    [JsonIgnore]
    public int HillCellIndex
    {
        get => this.CHill.InFate5FlyStarCellIndex;

    }

    /// <summary>
    /// 向宫的索引
    /// </summary>
    [JsonIgnore]
    public int ToCellIndex
    {
        get => this.ToHill.InFate5FlyStarCellIndex;

    }

    /// <summary>
    /// 坐山角度
    /// </summary>
    [JsonIgnore]
    public double HillAngle { get => this.ToAngle + 180 % 360; }

    private CHill _ToHill = default!;

    /// <summary>
    /// 向山
    /// </summary>
    [JsonIgnore]
    public CHill ToHill
    {
        get
        {
            if (_ToHill == null)
            {
                var da = this.ToAngle;
                _ToHill = C3YEx.C3YCHills.FirstOrDefault(x => x.Key.IsInRange(da)).Value;
            }

            return _ToHill;
        }
    }




    public FlyStarArea(double toAngle, IReadOnlyList<FlyStarCell> fscs, bool isReplaceGua = false)
    {
        this.ToAngle = toAngle;
        this.FlyStarCells = fscs;
        this.IsReplaceGua = IsReplaceGua;

    }


    private CHill _CHill = default!;

    /// <summary>
    /// 坐山
    /// </summary>
    [JsonIgnore]
    public CHill CHill
    {
        get
        {
            if (_CHill == null)
            {
                var da = this.HillAngle;
                _CHill = C3YEx.C3YCHills.FirstOrDefault(x => x.Key.IsInRange(da)).Value;
            }

            return _CHill;
        }
    }


    /// <summary>
    /// 后天八卦9宫飞星集合（运星、山星、向星）
    /// </summary>
    [JsonIgnore]
    public readonly IReadOnlyList<FlyStarCell> FlyStarCells { get; init; }

}

public struct FlyStarCell
{


    /// <summary>
    /// 原洛书数数组（按索引，左上为0=4（巽宫）...)
    /// </summary>
    //public static readonly int[] RawNumbers = new int[9] { 4, 9, 2, 3, 5, 7, 8, 1, 6 };
    //public readonly int AreaIndex { get ; }      // 宫位索引 (0-8 或 1-9)
    //public readonly int RawAreaNumber { get => this.AreaIndex + 1; }   //洛书原数
    public readonly FlyStar FateStar { get; init; }         // 运星/地盘星
    public readonly FlyStar ToStar { get; init; }     // 向星/飞星
    public readonly FlyStar HillStar { get; init; }     // 山星


    /// <summary>
    /// 标识是后天卦中的地、人、天（元龙）索引,按罗盘顺时针，即，0为地元龙
    /// </summary>
    public readonly int GuaHillIndex { get; init; }

    /// <summary>
    /// 宫位索引（后天卦）
    /// </summary>
    public readonly int AreaIndex { get => this.FateStar.AreaIndex; }

    /// <summary>
    /// 获得一个宫中的运星（大写中文）、山与向星（数字）的形式排列
    /// </summary>
    public readonly string FlyStarAreaText { get => FateStar.FlyStarGuaSub.AfterGuaSubCNQuantity + "\n" + this.HillStar.StarValue.ToString() + this.ToStar.StarValue.ToString(); }

}



/// <summary>
/// 表示紫白飞星类，用于管理飞星的名称、索引、数值、九宫方位以及对应的后天八卦属性。
/// <para>紫白飞星：年、月紫白，入中宫之星逆推，分布九宫位是顺飞。</para>
/// <para>为了方便使用，年紫白飞星方法：<see cref="YearFlyStar(int)"/> 的年值必须是立春后的年值。</para>
/// <para>月紫白飞星方法：<see cref="MonthFlyStars(LocClass)"/>（注：实际方法为 <see cref="MonthFlyStars(LocClass)"/>）需要传入年支类获得布满十二月飞星值，但九宫方位为 <see langword="null"/>，因为九宫飞布不存在。若要获得所有十二月的九宫方位应该使用 <see cref="GetFlyStars(int, bool, bool)"/> 方法重新获得，每月飞布宫位如：<c>GetFlyStars(MonthFlyStar.First().StarValue, true, true)</c> 获得正月飞布情况。</para>
/// <para>日紫白飞星：是按节气冬至后第一个甲子为一白顺飞，乙丑为二黑坤，夏至后第一个甲子为一日逆飞，乙丑为九紫。</para>
/// <para>时紫白飞星：是按天干阴阳顺逆飞，阳为顺飞，阴为逆飞。</para>
/// <para><span style="font-weight:bold;color:red;">重点是：每一个紫白中宫为 StarValue（星值），年、月、日、时紫白应该有独立的飞布宫位，则可使用九宫方位应使用 <see cref="GetFlyStars(int, bool, bool)"/> 方法重新获得。例如每月飞布宫位：<c>GetFlyStars(MonthFlyStar.First().StarValue, true, true)</c> 读取属性 <see cref="StarDirection"/> 获得九宫方位信息。</span></para>
/// </summary>
public class FlyStar
{




    /// <summary>
    /// 获取飞星信息全名（格式：区域方位名称：飞星名称）。
    /// </summary>
    public string FullName
    {
        get
        {
            return StarDirection != null ? this.StarDirection?.Name + "：" + this.Name : this.Name;
        }
    }

    /// <summary>
    /// 获取飞星名称（包含后天卦数、颜色及五行或中宫标识）。
    /// </summary>
    public string Name
    {
        get
        {
            string sn = this.FlyStarGuaSub.Name;
            if (sn == "黄") sn = "中";
            return this.FlyStarGuaSub.AfterGuaSubCNQuantity + this.FlyStarGuaSub.Color + sn;
        }
    }

    /// <summary>
    /// 获取飞星的宫位索引（后天宫位，范围通常为 0-8）。
    /// </summary>
    public int AreaIndex { get; private set; }

    /// <summary>
    /// 原宫位洛书数
    /// </summary>
    public int RawAreaNumber { get => this.AreaIndex + 1; }

    /// <summary>
    /// 获取入中数（中宫飞星原始数值）。
    /// </summary>
    public int CenterStarValue { get; private set; }
    /// <summary>
    /// 是否顺飞
    /// </summary>
    public bool IsAscending { get; private set; }

    /// <summary>
    /// 获取当前飞星数值（1-9）。
    /// </summary>
    public int StarValue { get; private set; }

    /// <summary>
    /// 获取飞星对应的后天卦信息。
    /// </summary>
    public GuaSubClass FlyStarGuaSub { get => GuaSubClass.GetAfterGuaSub(this.StarValue - 1); }

    /// <summary>
    /// 获取宫位对应的后天卦信息。
    /// </summary>
    public GuaSubClass AreaGuaSub { get => GuaSubClass.GetAfterGuaSub(this.AreaIndex); }

    /// <summary>
    /// 获取飞星对应的区域方位类实例。若无方位信息则为 <see langword="null"/>。
    /// </summary>
    public AreaDirection? StarDirection { get; private set; } = default!;

    /// <summary>
    /// 初始化 <see cref="FlyStar"/> 类的新实例，使用指定的后天卦名创建。
    /// </summary>
    /// <param name="afterGuaSubName">后天卦的名称。</param>
    /// <param name="CenterStarValue">飞星入中数，默认为 5。</param>
    /// <param name="IsAscending">是否顺飞（<see langword="true"/> 为顺飞，<see langword="false"/> 为逆飞），默认为 <see langword="true"/>。</param>
    public FlyStar(string afterGuaSubName, int CenterStarValue = 5, bool IsAscending = true) : this(GuaSubClass.AfterGuaSubNames.IndexOf(afterGuaSubName), CenterStarValue, IsAscending)
    {
    }

    /// <summary>
    /// 初始化 <see cref="FlyStar"/> 类的新实例，基于指定的后天卦索引创建。
    /// </summary>
    /// <param name="afterGuaSubIndex">后天卦位（宫位）的索引值 (0-8)。</param>
    /// <param name="CenterStarValue">飞星入中数，默认为 5。</param>
    /// <param name="IsAscending">是否顺飞（<see langword="true"/> 为顺飞，<see langword="false"/> 为逆飞），默认为 <see langword="true"/>。</param>
    /// <exception cref="ArgumentOutOfRangeException">当索引或入中数超出有效范围时抛出。</exception>
    [JsonConstructor]
    public FlyStar([JsonProperty(nameof(AreaIndex))] int afterGuaSubIndex, [JsonProperty(nameof(CenterStarValue))] int CenterStarValue = 5, [JsonProperty(nameof(IsAscending))] bool IsAscending = true)
    {
        if (afterGuaSubIndex < 0 || afterGuaSubIndex >= GuaSubClass.AfterGuaSubNames.Length)
            throw new ArgumentOutOfRangeException(nameof(afterGuaSubIndex));
        if (CenterStarValue < 1 || CenterStarValue > 9)
            throw new ArgumentOutOfRangeException(nameof(CenterStarValue));

        this.CenterStarValue = CenterStarValue;
        this.AreaIndex = afterGuaSubIndex;
        this.IsAscending = IsAscending;
        int baseValue = this.AreaIndex + 1; // 0=坎->1, 1=坤->2 ...
        int ipos;

        if (IsAscending)
        {
            // 顺飞公式
            ipos = baseValue + (CenterStarValue - 5);
            // 确保结果严格落在 1-9 的九宫范围内
            ipos = (ipos - 1) % 9 + 1;
            if (ipos < 1) ipos += 9;
        }
        else
        {
            // 逆飞正确公式：以 5 为基准反转位移
            ipos = (5 - baseValue) + CenterStarValue;
            ipos = (ipos - 1 + 90) % 9 + 1;
        }

        this.StarValue = ipos; // 当前宫位的飞星值 

        StarDirection = AreaDirection.GetAreaDirectionByFlyStar(this.AreaIndex + 1);
    }

    /// <summary>
    /// 是否为替卦
    /// </summary>
    /// <param name="angle"></param>
    /// <param name="borderThreshold">边界几度内属于替卦</param>
    /// <returns></returns>
    public static bool IsReplaceGua(double angle, double borderThreshold = 3.0)
    {
        double normAngle = NormalizeAngle(angle);

        CHill? hill = C3HEx.C3YCHills
            .Where(x => x.Key.IsInRange(normAngle))
            .Select(kv => kv.Value)
            .FirstOrDefault();

        if (hill is null)
        {
            throw new ArgumentOutOfRangeException(nameof(angle), $"角度 {angle} 未匹配到二十四山区间。");
        }

        double start = NormalizeAngle(hill.CRangeDegree.Start);
        double end = NormalizeAngle(hill.CRangeDegree.End);
        if (end <= start)
        {
            end += 360.0; // 处理跨 0/360° 区间（如子山 352.5° ~ 367.5°）
        }

        double halfSpan = (end - start) / 2.0; // 标准为 7.5°
        double hillCenter = NormalizeAngle((start + end) / 2.0);
        double diffFromCenter = CircularDiff(normAngle, hillCenter);

        // 距离两山交界线的最小角距
        double distToBorder = halfSpan - diffFromCenter;

        // 距交界线小于（或小于等于）3° 即为替卦
        return distToBorder < borderThreshold;
    }

    private static double NormalizeAngle(double deg)
    {
        double res = deg % 360.0;
        return res < 0 ? res + 360.0 : res;
    }

    private static double CircularDiff(double a, double b)
    {
        double diff = Math.Abs(NormalizeAngle(a) - NormalizeAngle(b));
        return diff > 180.0 ? 360.0 - diff : diff;
    }

    /// <summary>
    /// 获得当前远运
    /// </summary>
    /// <returns></returns>
    public static int GetNowFate()
    {

        return LunarYear.FromYear(DateTime.Now.Year).Twenty.Index + 1; //当前元运 

    }

    /// <summary>
    /// 获得某角度中的玄空飞星的结构（包括替卦）
    /// </summary>
    /// <param name="ToAngle">罗盘所在角度</param>
    /// <param name="FateNumber">当前运盘</param>
    /// <param name="CompatibleDegree">替卦兼度（若小于这个度数则为替卦）</param>
    /// <param name="SortByCellIndex">是否按九宫后天卦序索引排序(按左上角巽宫索引为0，离宫为1....排列，可便于画图)</param>
    /// <returns></returns>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public static FlyStarArea GetFlyStarArea(double ToAngle, int FateNumber = 0, double CompatibleDegree = 3, bool SortByCellIndex = true)
    {

        if (FateNumber < 0 && FateNumber > 9) throw new ArgumentOutOfRangeException($"元运值：【{FateNumber}】只能是0至9，0为当前时间元运");
        if (FateNumber == 0)
        {
            FateNumber = GetNowFate(); //当前元运 
        }


        var Fatels = GetFlyStars(FateNumber); //运盘列表
                                              // 1. 规范化输入的向度在 0 ~ 360 之间
        ToAngle = (ToAngle % 360 + 360) % 360;

        // 2. 【核心修复】通过向度计算坐山度数，并严格限制在 0 ~ 360 范围内
        double HillAngle = (ToAngle + 180) % 360;

        CHill TC = C3HEx.C3YCHills.Where(x => x.Key.IsInRange(ToAngle)).Select(kv => kv.Value).FirstOrDefault(); //向山（正针）二十四山所在的位置

        // 3. 获得坐山（正针）二十四山所在的对象
        CHill HC = C3HEx.C3YCHills.Where(x => x.Key.IsInRange(HillAngle)).Select(kv => kv.Value).FirstOrDefault();
        if (HC == null) throw new InvalidOperationException($"无法找到对应的坐山度数：{HillAngle}");
        GuaSubClass HGC = HC.GetAfterGua(); //获得所在的后天卦
        var HCFate = Fatels.FirstOrDefault(x => x.AreaGuaSub.AfterGuaIndex == HGC.AfterGuaIndex); //坐山所在运盘的飞星         
        int HCenterValue = HCFate.StarValue;


        GuaSubClass TGC = TC.GetAfterGua(); //获得所在的后天卦
        var TCFate = Fatels.FirstOrDefault(x => x.AreaGuaSub.AfterGuaIndex == TGC.AfterGuaIndex); //向山所在运盘的飞星
        int TCenterValue = TCFate.StarValue;

        bool IsReplace = IsReplaceGua(ToAngle, CompatibleDegree);


        List<FlyStar> HCLS = default!; //山星列表
        List<FlyStar> TCLS = default!;//向星列表

        if (!IsReplace)//下卦
        {


            //========================山星==============================



            bool Ascing = true;
            if (HCenterValue == 5)//如果是五黄星，则以山向阴阳为准
            {
                Ascing = HC.IsSun;
            }
            else
            {

                var h = HCFate.FlyStarGuaSub.GetC24Hills(HillType.CHill, HillYinYangType.C3Y).Select(kv => kv.Value).ElementAt(HC.YuanLongIndex);//获得所在运星中后天卦三山中的索引山(即三元龙山）
                Ascing = h.IsSun;//以这个阴阳顺逆飞

            }


            HCLS = GetFlyStars(HCenterValue, Ascing);//获得所有山星的飞星集合

            //========================山星==============================


            //========================向星==============================






            if (TCenterValue == 5)//如果是五黄星，则以山向阴阳为准
            {
                Ascing = TC.IsSun;
            }
            else
            {

                var h = TCFate.FlyStarGuaSub.GetC24Hills(HillType.CHill, HillYinYangType.C3Y).Select(kv => kv.Value).ElementAt(TC.YuanLongIndex);//获得所在运星中后天卦三山中的索引山
                Ascing = h.IsSun;//以这个阴阳顺逆飞

            }

            TCLS = GetFlyStars(TCenterValue, Ascing);//获得所有山星的飞星集合

            //========================向星==============================

        }
        else //替卦
        {

            bool Ascing = true;
            if (HCenterValue == 5)//如果是五黄星，则以山向阴阳为准
            {
                Ascing = HC.IsSun;
            }
            else
            {
                var RHC = GetReplaceGuaCenter(HC, Fatels);//获得替卦所在的山
                HCenterValue = RHC.StarValue; //替卦值
                Ascing = RHC.IsAsc; //替卦山的阴阳

            }

            HCLS = GetFlyStars(HCenterValue, Ascing);//获得所有山星的飞星集合



            if (TCenterValue == 5)//如果是五黄星，则以山向阴阳为准
            {
                Ascing = HC.IsSun;
            }
            else
            {
                var RTC = GetReplaceGuaCenter(TC, Fatels);//获得替卦所在的山
                TCenterValue = RTC.StarValue; //替卦值
                Ascing = RTC.IsAsc; //替卦山的阴阳

            }

            TCLS = GetFlyStars(TCenterValue, Ascing);//获得所有山星的飞星集合

        }


        if (Fatels == null || HCLS == null || TCLS == null || Fatels.Count != HCLS.Count || Fatels.Count != TCLS.Count) throw new Exception("运算有误！");

        List<FlyStarCell> fstcells = new();
        for (int i = 0; i < Fatels.Count; i++)
        {
            fstcells.Add(new FlyStarCell { FateStar = Fatels[i], HillStar = HCLS[i], ToStar = TCLS[i], GuaHillIndex = HC.YuanLongIndex });
        }

        if (SortByCellIndex)//按左上角排列
        {
            //List<FlyStarCell> lsn = new();
            //var CellIndexs = new int[9] { 4, 9, 2, 3, 5, 7, 8, 1, 6 }; //按左上角排列
            //for (int i = 0; i < CellIndexs.Length; i++)
            //{
            //    lsn.Add(fstcells.First(x => x.FateStar.AreaIndex + 1 == CellIndexs[i]));
            //}

            fstcells = SortByCellIndex<FlyStarCell>(fstcells);
        }
        FlyStarArea FSA = new(ToAngle, fstcells, IsReplace);
        return FSA;
        //  return SortByCellIndex ? fstcells.OrderBy(x => x.FateStar.AreaIndex).ToList() : fstcells;

    }
    /// <summary>
    /// 天心正运(五运）飞星集合
    /// </summary>
    public static readonly List<FlyStar> Fate5FlyStars = FlyStar.GetFlyStars(5);

    /// <summary>
    /// 天心正运(五运）飞星集合，已按宫位排列
    /// </summary>
    public static readonly List<FlyStar> Fate5FlyStarsBySort = SortByCellIndex<FlyStar>(Fate5FlyStars);
    /// <summary>
    /// 按后天宫位排序：左上为【492】，中左【357】，右下【816】
    /// 有利于程序排列由0-8 宫位排列
    /// </summary>
    /// <typeparam name="T">只支持【FlyStarCell】和【FlyStar】两种类型</typeparam>
    /// <param name="Sourcels">原数据</param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public static List<T> SortByCellIndex<T>(List<T> Sourcels)
    {
        int[] CellIndexs = { 4, 9, 2, 3, 5, 7, 8, 1, 6 };
        if (typeof(T) == typeof(FlyStarCell))
        {
            var csls = Sourcels.Cast<FlyStarCell>().ToList();
            // 先建字典，避免循环里反复 First
            var dict = csls.ToDictionary(x => x.FateStar.AreaIndex + 1);

            var lsc = CellIndexs
                .Select(idx => dict[idx])
                .ToList();
            return (List<T>)(object)lsc;
        }
        else if (typeof(T) == typeof(FlyStar))
        {
            var csls = Sourcels.Cast<FlyStar>().ToList();
            // 先建字典，避免循环里反复 First
            var dict = csls.ToDictionary(x => x.AreaIndex + 1);

            var lsc = CellIndexs
                .Select(idx => dict[idx])
                .ToList();
            return (List<T>)(object)lsc;
        }
        else
        {
            throw new Exception("只支持【FlyStarCell】和【FlyStar】两种类型");
        }


    }



    //=================中洲派替卦口诀只用13山==============================
    //替星只用十三星，却用贪狼配甲申；用替巨门壬卯乙，丑艮丙山替破军；巽卦三山皆武曲，庚寅右弼两星临；阴逆阳顺隔一位，是为空位忌流神
    //甲,申,壬,卯,乙,丑,艮,丙,辰,巽,巳,庚,寅
    //=================中洲派替卦口诀只用13山==============================

    /// <summary>
    /// 沈氏玄空替卦口诀：子癸并甲申，贪狼一路行；壬卯乙未坤，五位为巨门；乾亥辰巽巳，连戌武曲名；酉辛丑艮丙，天星说破军；寅午庚丁上，右弼四星临
    /// </summary>
    private static readonly Dictionary<int, string> ReplaceGuaDC = new() { { 1, "子癸甲申" }, { 2, "壬卯乙未坤" }, { 6, "乾亥辰巽巳戌" }, { 7, "酉辛丑艮丙" }, { 9, "寅午庚丁" } };

    /// <summary>
    /// 获得替卦的山星与向星
    /// </summary>
    /// <param name="C">用于计算的正针24山</param> 
    /// <param name="FateLS">运星列表（必须是中宫为0索引）</param>
    /// <returns></returns>
    public static (int StarValue, bool IsAsc) GetReplaceGuaCenter(CHill C, List<FlyStar> FateLS)
    {
        GuaSubClass HGC = C.GetAfterGua(); //获得所在的后天卦

        var HCFate = FateLS.FirstOrDefault(x => x.AreaGuaSub.AfterGuaIndex == HGC.AfterGuaIndex); //坐山所在运盘的飞星

        if (HCFate.StarValue == 5)//如果是五黄星，则以山向阴阳为准
        {
            throw new Exception("计算替卦中宫星值不能为5");
        }
        else
        {

            var h = HCFate.FlyStarGuaSub.GetC24Hills(HillType.CHill, HillYinYangType.C3Y).Select(kv => kv.Value).ElementAt(C.YuanLongIndex);//获得所在运星中后天卦三山中的索引山(即三元龙山）
            var kv = ReplaceGuaDC.First(kv => kv.Value.IndexOf(h.Name) > -1);//根据替卦口诀获得替卦数
            return (kv.Key, h.IsSun);

        }

    }


    /// <summary>
    /// 获取所有后天卦位对应的飞星信息集合。
    /// </summary>
    /// <param name="CenterStarValue">入中飞星值，默认为 5。</param>
    /// <param name="IsAscending">是否顺飞，默认为 <see langword="true"/>。</param>
    /// <param name="SortStar5First">是否从五黄排序，默认为 <see langword="true"/>。</param>
    /// <returns>返回包含所有九宫方位飞星实例的列表（<see cref="List{FlyStar}"/>）。</returns>
    public static List<FlyStar> GetFlyStars(int CenterStarValue = 5, bool IsAscending = true, bool SortStar5First = true)
    {
        List<FlyStar> ls = new List<FlyStar>();
        for (int i = 0; i < GuaSubClass.AfterGuaSubNames.Length; i++)
        {
            FlyStar fs = new FlyStar(i, CenterStarValue, IsAscending);
            ls.Add(fs);
        }
        if (SortStar5First)
        {
            List<FlyStar> nls = new List<FlyStar>();
            int[] sI = [4, 5, 6, 7, 8, 0, 1, 2, 3]; // 按宫位排(洛数索引）
            for (int i = 0; i < sI.Length; i++)
            {
                nls.Add(ls.Where(x => x.AreaIndex == sI[i]).First());
            }
            ls = nls;
        }
        return ls;
    }

    /// <summary>
    /// 获得年紫白飞星信息（中宫信息）。
    /// </summary>
    /// <param name="Year">年值（必须是立春后）。</param>
    /// <returns>返回对应年份的入中飞星实例（<see cref="FlyStar"/>）。</returns>
    public static FlyStar YearFlyStar(int Year)
    {
        (int Year, int CenterStarValue) BaseValue = (2026, 1);
        int iy = 0;
        if (Year == BaseValue.Year)
        {
            iy = BaseValue.CenterStarValue;
        }
        else
        {
            iy = (Year - BaseValue.Year);
            if (iy >= 0) iy -= BaseValue.CenterStarValue;
            if (iy < 0) iy = 9 - (BaseValue.CenterStarValue - iy) % 9;
            Debug.Print((iy % 9).ToString());
            iy = 9 - (iy % 9);
        }

        return new FlyStar(4, iy, true); // 固定取五黄宫值，顺飞
    }

    /// <summary>
    /// 获得十二个月的月紫白飞星信息（中宫信息），返回字典中 Key 为地支类（如寅为正月，卯为二月）。
    /// <para>注：十二月紫白本身不存在方位信息，为防止误解已将 <see cref="StarDirection"/> 设置为 <see langword="null"/>。若需详细获得每月中的方位信息，请使用入参调用 <see cref="GetFlyStars(int, bool, bool)"/> 获取月中飞布情况。</para>
    /// </summary>
    /// <param name="YearLoc">年支实例（<see cref="LocClass"/>）。</param>
    /// <returns>返回地支与月飞星中宫信息的字典。</returns>
    public static Dictionary<LocClass, FlyStar> MonthFlyStars(LocClass YearLoc)
    {
        string sc = YearLoc.Name;
        List<FlyStar> ls = new List<FlyStar>();
        if ("子午卯酉".IndexOf(sc) > -1) // 8 入中
        {
            ls = FlyStar.GetFlyStars(8, false);
        }
        else if ("辰戌丑未".IndexOf(sc) > -1) // 5 入中
        {
            ls = FlyStar.GetFlyStars(5, false);
        }
        else // 2 入中
        {
            ls = FlyStar.GetFlyStars(2, false);
        }

        Dictionary<LocClass, FlyStar> dc = new();
        for (int i = 0; i < ls.Count; i++) // 寅为正月 -> 戌月
        {
            ls[i].StarDirection = null; // 因为十二月紫白不存在方位信息，为不误解设置 null
            dc.Add(new LocClass(LocClass.LocNames[i + 2]), ls[i]);
        }
        dc.Add(new LocClass(LocClass.LocNames[11]), ls[0]); // 亥
        dc.Add(new LocClass(LocClass.LocNames[0]), ls[1]);  // 子
        dc.Add(new LocClass(LocClass.LocNames[1]), ls[2]);  // 丑

        return dc;
    }

    /// <summary>
    /// 获得十二个月的月紫白飞星信息（中宫信息），返回字典中 Key 为干支类（<see cref="SkyLoc"/>）。
    /// <para>注：十二月紫白本身不存在方位信息，若需详细获得每月中的方位信息，请使用入参调用 <see cref="GetFlyStars(int, bool, bool)"/> 获取月中飞布情况。</para>
    /// </summary>
    /// <param name="YearSL">年干支实例（<see cref="SkyLoc"/>）。</param>
    /// <returns>返回干支和月飞星信息的字典。</returns>
    public static Dictionary<SkyLoc, FlyStar> MonthFlyStars(SkyLoc YearSL)
    {
        var ldc = MonthFlyStars(YearSL.Loc);
        Dictionary<SkyLoc, FlyStar> lsdc = new();
        foreach (var kvp in ldc)
        {
            lsdc.Add(SkyLoc.FiveTiger(YearSL.Sky, kvp.Key), kvp.Value);
        }

        return lsdc;
    }

    /// <summary>
    /// 获取指定日期的日紫白飞星信息（不包括当天的九宫方位信息）。
    /// <para>注：日紫白本身暂无默认方位信息，若需详细获得每日中的方位信息，请使用属性 <see cref="StarValue"/> 作为入参调用 <see cref="GetFlyStars(int, bool, bool)"/> 获得飞布情况。</para>
    /// </summary>
    /// <param name="dt">公历日期。</param>
    /// <returns>返回包含日干支与飞星信息的元组。</returns>
    public static (SkyLoc DaySL, FlyStar FlyStar) DayFlyStar(DateTime dt)
    {
        if (dt == DateTime.MinValue) return default;

        var sd = dt.ToSolarDay();
        var sld = sd.GetSixtyCycleDay();
        var ns = sld.NineStar;
        int AfterGuaSubIndex = ns.Index; // 后天八卦位置（飞星位置）
        var fs = new FlyStar(4, AfterGuaSubIndex + 1); // 固定为卦位入中宫位，读取5五黄位置
        fs.StarDirection = null; // 因为紫白暂不带方位信息，设为 null 避免误解
        return (new SkyLoc(sld.GetName()), fs);
    }

    /// <summary>
    /// 根据公历年月获取当月所有日期的日紫白飞星信息集合（不包括当天的九宫方位信息）。
    /// <para>注：日紫白本身暂无默认方位信息，若需详细获得每日中的方位信息，请使用属性 <see cref="StarValue"/> 作为入参调用 <see cref="GetFlyStars(int, bool, bool)"/> 获得飞布情况。</para>
    /// </summary>
    /// <param name="dt">公历日期（指定年月）。</param>       
    /// <returns>返回日期干支与飞星信息的字典，若日期无效则返回 <see langword="null"/>。</returns>
    public static Dictionary<SkyLoc, FlyStar>? DayFlyStars(DateTime dt)
    {
        if (dt == DateTime.MinValue) return default;
        Dictionary<SkyLoc, FlyStar> dc = new();
        int MaxDays = DateTime.DaysInMonth(dt.Year, dt.Month);
        for (int i = 1; i <= MaxDays; i++)
        {
            var fs = DayFlyStar(new DateTime(dt.Year, dt.Month, i));
            dc[fs.DaySL] = fs.FlyStar;
        }

        return dc;
    }



    /// <summary>
    /// 根据月支判断是否自动获得时飞星的顺逆（非午月子月则是强制自动识别阳顺阴逆为ture，否则为false）
    /// </summary>
    /// <param name="MonthLoc">月支</param>
    /// <returns></returns>
    public static bool HuorFlyStarIsAutoSort(LocClass MonthLoc)
    {
        return "午子".IndexOf(MonthLoc.Name) == -1; //非午月子月则是强制自动识别阳顺阴逆，否则按手动传入(out  出参)
    }

    /// <summary>
    /// 根据月令（阳顺阴逆）获得时紫白飞星信息（不包含当前时辰的九宫方位信息）。
    /// <para>注：时紫白本身暂无默认方位信息，若需详细获得每日中的方位信息，请使用属性 <see cref="FlyStar.StarValue"/> 作为入参调用 <see cref="FlyStar.GetFlyStars(int, bool, bool)"/> 获得飞布情况。</para>
    /// </summary>
    /// <param name="MonthLoc">月支。用于辅助判断阴阳顺逆，只有午月（通常夏至前后）和亥月（通常冬至前后）由于跨节气需要手动指定顺逆。</param>
    /// <param name="DayLoc">日支。用于根据顺逆规则推出子时入中宫之数。</param>
    /// <param name="HourLoc">要获取的目标时支（如子、丑、寅等）。</param>
    /// <param name="IsAsc">顺逆标志（<see langword="true"/> 为顺飞，<see langword="false"/> 为逆飞）。在无法自动识别的特殊月份时作为手动传入的依据。</param>
    /// <param name="IsAutoSort">输出参数（<see langword="out"/>）。指示是否为非午月、子月（代码中判断逻辑对应“午子”），若是则强制自动识别阳顺阴逆；否则使用传入的 <paramref name="IsAsc"/>。</param>
    /// <returns>返回对应 <paramref name="HourLoc"/> 时辰的时紫白飞星实例（<see cref="FlyStar"/>），若无效则可能返回 <see langword="null"/>。</returns>
    public static FlyStar? HourFlyStar(LocClass MonthLoc, LocClass DayLoc, LocClass HourLoc, bool IsAsc, out bool IsAutoSort)
    {
        //1、冬至以后到夏至以前（阳遁）顺飞，夏至后冬至前（阴遁）逆飞

        //2、日支
        //冬至后：  子午卯酉日：子时起 一白（1）  辰戌丑未日：子时起 四绿（4）  寅申巳亥日：子时起 七赤（7）  
        //夏至后：  子午卯酉日：子时起 九紫（9）  辰戌丑未日：子时起 六白（6）  寅申巳亥日：子时起 三碧（3）

        //======月支辅助判断顺逆，只有午月（夏至）和亥月（冬至）需要手动指定顺逆,因午月亥月无法确定节气=========
        IsAutoSort = "午子".IndexOf(MonthLoc.Name) == -1; //非午月子月则是强制自动识别阳顺阴逆，否则按手动传入(out  出参)
        if (MonthLoc.Index > 0 && MonthLoc.Index < 6)//冬至后 丑月至巳月(5个月） 为阳遁顺
        {
            IsAsc = true;
        }
        else if (MonthLoc.Index > 6 && MonthLoc.Index <= 11)//夏至后 未月至亥月 为阴遁逆
        {
            IsAsc = false;

        }//剩下的是午月或亥月按手动传入顺序
         //======月支辅助判断顺逆，只有午月（夏至）和亥月（冬至）需要手动指定顺逆,因午月亥月无法确定节气=========

        //============日支按顺逆推出入中宫之数=================================
        string dl = DayLoc.Name;
        int HourStarValue = 0;
        if ("子午卯酉".IndexOf(dl) > -1) // 阳遁顺1, 阴遁逆9
        {
            HourStarValue = IsAsc ? 1 : 9;
        }
        else if ("辰戌丑未".IndexOf(dl) > -1) // 阳遁顺4, 阴遁逆6
        {
            HourStarValue = IsAsc ? 4 : 6;
        }
        else  // 阳遁顺4, 阴遁逆6
        {
            HourStarValue = IsAsc ? 7 : 3;
        }
        //============日支按顺逆推出入中宫之数=================================

        int hlIndex = LocClass.LocNames.IndexOf(HourLoc.Name);//取出读取时支位置

        hlIndex = hlIndex % 9; //共12个地支，超出的用余数处理
        hlIndex += 4; //五黄为中宫(子为0）
        hlIndex = hlIndex % 9;
        var fs = new FlyStar(hlIndex, HourStarValue, IsAsc);//按时星去取相关宫位
        fs.StarDirection = null;// 因为紫白不含独立方位，设为 null 避免误解


        return fs;

    }

    /// <summary>
    /// 根据月令（阳顺阴逆），获得当天所有的时紫白飞星信息（不包含当前时辰的九宫方位信息）。
    /// <para>注：时紫白本身暂无默认方位信息，若需详细获得每日中的方位信息，请使用属性 <see cref="FlyStar.StarValue"/> 作为入参调用 <see cref="FlyStar.GetFlyStars(int, bool, bool)"/> 获得飞布情况。</para>
    /// </summary>
    /// <param name="MonthLoc">月支。用于辅助判断阴阳顺逆，只有午月（通常夏至前后）和亥月（通常冬至前后）由于跨节气需要手动指定顺逆。</param>
    /// <param name="DayLoc">日支。用于根据顺逆规则推出子时入中宫之数。</param>
    /// <param name="IsAsc">顺逆标志（<see langword="true"/> 为顺飞，<see langword="false"/> 为逆飞）。在无法自动识别的特殊月份时作为手动传入的依据。</param>
    /// <param name="IsAutoSort">输出参数（<see langword="out"/>）。指示是否自动识别了顺逆关系。</param>
    /// <returns>返回包含全天十二个时辰地支与对应时紫白飞星信息的字典（<see cref="Dictionary{LocClass, FlyStar}"/>）。</returns>
    public static Dictionary<LocClass, FlyStar> HourFlyStars(LocClass MonthLoc, LocClass DayLoc, bool IsAsc, out bool IsAutoSort)
    {

        Dictionary<LocClass, FlyStar> dc = new();
        bool b = false;
        for (int i = 0; i < LocClass.LocNames.Length; i++)
        {
            var hlc = new LocClass(i);

            var fs = HourFlyStar(MonthLoc, DayLoc, hlc, IsAsc, out b);
            dc[hlc] = fs;

        }
        IsAutoSort = b;
        return dc;
    }

    /// <summary>
    /// 获取指定时间的时紫白飞星信息（不包含当前时辰的九宫方位信息）。
    /// <para>注：时紫白本身暂无默认方位信息，若需详细获得每日中的方位信息，请使用属性 <see cref="StarValue"/> 作为入参调用 <see cref="GetFlyStars(int, bool, bool)"/> 获得飞布情况。</para>
    /// </summary>
    /// <param name="dt">要获得的公历时间（<see cref="DateTime"/>）。</param>
    /// <returns>返回包含时辰干支与带方位飞星信息的元组。</returns>
    public static (SkyLoc HourSL, FlyStar FlyStar) HourFlyStar(DateTime dt)
    {
        if (dt == DateTime.MinValue) return default;

        var sd = dt.ToSolarTime();
        var sld = sd.GetSixtyCycleHour();
        var ns = sld.NineStar;
        string nn = ns.GetName();
        int AfterGuaSubIndex = GuaSubClass.AfterGuaSubNumerics.IndexOf(nn); // 后天八卦位置（飞星位置）
        var fs = new FlyStar(4, AfterGuaSubIndex + 1); // 固定为卦位入中宫位，读取5五黄位置
        fs.StarDirection = null; // 因为紫白不含独立方位，设为 null 避免误解
        return (new SkyLoc(sld.GetName()), fs);
    }

    /// <summary>
    /// 获取当天所有时辰的时紫白飞星信息（不包含对应时辰的九宫方位信息）。 
    /// <para>注：时紫白本身暂无默认方位信息，若需详细获得每日中的方位信息，请使用属性 <see cref="StarValue"/> 作为入参调用 <see cref="GetFlyStars(int, bool, bool)"/> 获得飞布情况。</para>
    /// </summary>
    /// <param name="dt">当天的公历日期（<see cref="DateTime"/>）。</param>

    /// <returns>返回当日所有时辰干支与飞星信息的字典，若日期无效则返回 <see langword="null"/>。</returns>
    public static Dictionary<SkyLoc, FlyStar>? HourFlyStars(DateTime dt)
    {
        if (dt == DateTime.MinValue) return default;
        Dictionary<SkyLoc, FlyStar> dc = new();
        for (int i = 0; i < 24; i += 2)
        {
            DateTime tmpdt = new DateTime(dt.Year, dt.Month, dt.Day, i, 30, 00); // 日默认为 30分钟
            var lf = HourFlyStar(tmpdt);

            dc.Add(lf.HourSL, lf.FlyStar);
        }

        return dc;
    }

    /// <summary>
    /// 返回当前飞星的默认全名字符串表示。
    /// </summary>
    /// <returns>返回 <see cref="FullName"/> 属性的值。</returns>
    public override string ToString()
    {
        return this.FullName;
    }
}
