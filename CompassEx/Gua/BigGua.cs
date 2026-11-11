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

using CommLib;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace CompassEx.Gua;



/// <summary>
/// 对应BigGuaGoodDayType中的Category 类型
/// </summary>
public readonly struct BigGuaGoodDayTypeCategory
{
    public readonly int Score { get; init; }
    public readonly string? RoleName { get; init; }
    public readonly string? Info { get; init; }

    public readonly string Description { get; init; }



    /// <summary>
    /// 全部一致才有BigGuaGoodDayType中的状态，如：GuaPure 值为3，如果入参是4个匹配卦，但只有2个同或或3个相同，则不能使用这个属性，综合指数则不加入。
    /// </summary>
    public readonly bool IsAllMatch { get; init; }
}



/// <summary>
/// 玄空大卦合卦吉课类型
/// </summary>
public enum BigGuaGoodDayType
{
    None = 0,

    [Description("一卦纯清"), Category("{Score:180,IsAllMatch:true }")]
    GuaPure = 1,

    /// <summary>
    /// 卦气纯清
    /// </summary>
    [Description("卦气纯清"), Category("{Score:90,IsAllMatch:true }")]
    GuaQiPure = GuaPure * 2,
    /// <summary>
    /// 卦运纯清
    /// </summary>
    [Description("卦运纯清"), Category("{Score:90 ,IsAllMatch:true}")]
    GuaFatePure = GuaQiPure * 2,


    /// <summary>
    /// 卦气合5
    /// </summary>
    [Description("卦气合五"), Category("{Score:80 }")]
    GuaQiFit5 = GuaFatePure * 2,
    /// <summary>
    /// 卦气合10
    /// </summary>
    [Description("卦气合十"), Category("{Score:80 }")]
    GuaQiFit10 = GuaQiFit5 * 2,
    /// <summary>
    /// 卦气合15
    /// </summary>
    [Description("卦气合十五"), Category("{Score:80 }")]
    GuaQiFit15 = GuaQiFit10 * 2,
    /// <summary>
    /// 卦运合五
    /// </summary>
    [Description("卦运合五"), Category("{Score:80 }")]
    GuaFateFit5 = GuaQiFit15 * 2,
    /// <summary>
    /// 卦运合十
    /// </summary>
    [Description("卦运合十"), Category("{Score:80 }")]
    GuaFateFit10 = GuaFateFit5 * 2,
    /// <summary>
    /// 卦运合十五
    /// </summary>
    [Description("卦运合十五"), Category("{Score:80 }")]
    GuaFateFit15 = GuaFateFit10 * 2,
    /// <summary>
    /// 卦气合生成
    /// </summary>
    [Description("卦气合生成"), Category("{Score:75 }")]
    GuaQiFitShengCheng = GuaFateFit15 * 2,

    /// <summary>
    /// 卦运合生成
    /// </summary>
    [Description("卦运合生成"), Category("{Score:75 }")]
    GuaFateFitShengCheng = GuaQiFitShengCheng * 2,


    /// <summary>
    /// 卦运相通：则：一三、二四、六八、七九相通
    /// </summary>
    [Description("卦运相通"), Category("{Score:70 }")]
    GuaFateXiangTong = GuaFateFitShengCheng * 2,


    /// <summary>
    /// 子息卦：则：下卦相同，或上卦相同（翻出），为一家子息，如：乾卦为父母：子息共14个子息卦
    /// </summary>
    [Description("子息卦"), Category("{Score:60 }")]
    GuaZiXi = GuaFateXiangTong * 2,



    /// <summary>
    /// 本运子息卦(流行父母子息卦）：则：卦运相同的七个卦
    /// </summary>
    [Description("本运子息卦(流行父母子息卦）"), Category("{Score:60 }")]
    GuaFateZiXi = GuaZiXi * 2,


    /// <summary>
    /// 伏吟:坐山卦与来龙卦一至为伏吟，大凶.专用于坐山与来龙
    /// </summary>
    [Description("伏吟"), Category("{Score:-100,RoleName:'坐山,来龙',Info:'坐山卦与来龙卦一至为伏吟，大凶' }")]
    FuYin = GuaFateZiXi * 2,
    /// <summary>
    /// 反吟:坐山卦气与来龙卦气一至为反吟为劫运，大凶。专用于坐山与来龙
    /// </summary>
    [Description("反吟"), Category("{Score:-80,RoleName:'坐山,来龙',Info:'坐山卦气与来龙卦气一至为反吟，大凶' }")]
    FanYin = FuYin * 2,




    /// <summary>
    /// 全部
    /// </summary>
    All = int.MaxValue
}



public readonly struct BigGuaFitResult
{
    /// <summary>
    /// 源卦
    /// </summary>
    public readonly GuaElement SourceGua { get; }


    /// <summary>
    /// 对碰卦
    /// </summary>
    public readonly GuaElement TargetGua { get; }



    // 命中的吉课类型
    public readonly BigGuaGoodDayType DayType { get; }


    public BigGuaFitResult(GuaElement sourceGua, GuaElement targetGua, BigGuaGoodDayType dayType)
    {
        SourceGua = sourceGua;

        TargetGua = targetGua;

        DayType = dayType;

    }





    /// <summary>
    /// 将原本的方法改造成只读计算属性
    /// 外部调用时就像访问普通字段一样直观：result.Description
    /// </summary>
    public readonly string Description
    {
        get
        {
            if (DayType == BigGuaGoodDayType.None)
                return $"{SourceGua.RoleName}【{SourceGua.Gua.Name}】 与 {TargetGua.RoleName}【{TargetGua.Gua.Name}】: 无直接合局";

            var descriptions = DayType.GetEnumDescription();
            string sInfo = $"{SourceGua.RoleName}【{SourceGua.Gua.Name}】 ⟷ {TargetGua.RoleName}【{TargetGua.Gua.Name}】 ➔ [{string.Join(", ", descriptions)}]";
            //if (DayType.HasFlag(BigGuaGoodDayType.GuaPure))
            //{
            //    sInfo = $"<span style='color:red;font-weight:bold;'>{BigGuaGoodDayType.GuaPure.GetEnumDescription()}</span>" + sInfo;
            //}
            return sInfo;
        }
    }
}

/// <summary>
/// 带有堪舆角色的卦要素（如：来龙、坐山、向首、水口、年柱、日柱等）
/// </summary>
public readonly struct GuaElement
{
    /// <summary>
    /// 角色名称（如 "来龙", "坐山", "向首", "日柱" 等）
    /// </summary>
    public readonly string RoleName { get; }

    /// <summary>
    /// 唯一标识(内存中的标识）
    /// </summary>
    public readonly Guid ID = Guid.NewGuid();

    /// <summary>
    /// 对应的卦实例
    /// </summary>
    public readonly GuaClass Gua { get; }
    /// <summary>
    /// 是否为变出的卦
    /// </summary>
    public readonly bool IsGuaChanged { get; }

    public GuaElement(string roleName, GuaClass gua, bool isGuaChanged)
    {
        RoleName = roleName;
        Gua = gua;
        this.IsGuaChanged = isGuaChanged;
    }
}


/// <summary>
/// 代表整个矩阵网状对校的全局评估结果（针对某一个具体时辰或局）
/// </summary>
public readonly struct BigGuaEvaluationResult
{
    // 当前局的所有有效合局明细
    public readonly IReadOnlyList<BigGuaFitResult> PairResults { get; }

    public readonly IReadOnlyList<GuaElement> SourceGuaEles { get; }

    // 参与碰撞的总要素数量
    public readonly int ElementCount { get; }

    public BigGuaEvaluationResult(IReadOnlyList<BigGuaFitResult> pairResults, IReadOnlyList<GuaElement> souceGEs)
    {
        PairResults = pairResults;
        ElementCount = souceGEs.Count;
        this.SourceGuaEles = souceGEs;
    }

    /// <summary>
    /// 是否包含任何有效的合局
    /// </summary>
    public bool HasAnyFit
    {
        get
        {
            if (PairResults == null || !PairResults.Any()) return false;

            Dictionary<Guid, bool> dc = new();
            foreach (var sge in this.SourceGuaEles)
            {
                dc[sge.ID] = false;

                foreach (var pg in PairResults)
                {

                    if ((pg.SourceGua.ID.Equals(sge.ID) || pg.TargetGua.ID.Equals(sge.ID)) && dc[sge.ID] == false)
                    {
                        dc[sge.ID] = true;
                        break;
                    }

                }

            }

            return !dc.Any(kv => kv.Value == false);//全部有，则为true

        }
    }

    /// <summary>
    /// 全局综合评分或大吉等级判定（可根据业务规则自由扩展）
    /// 评分标准：
    /// 1、卦运与卦气同时一卦纯清：180
    /// 2、卦气一卦纯清：90
    /// 3、卦运一卦纯清：90
    /// 4、卦运或卦气合五、合十、合十五：80
    /// 5、卦气或卦运合生成：75
    /// 7、卦运相通：70
    /// </summary>
    public int TotalScore
    {
        get
        {
            if (!HasAnyFit) return 0;

            int score = 0;
            BigGuaGoodDayType DISTINCTValue = BigGuaGoodDayType.None;



            Dictionary<BigGuaGoodDayType, bool> LessDC = new();//用于减去的值（全部匹配的类型如果不是全部匹配，则需要去掉这个标志）
            foreach (var r in PairResults)
            {
                DISTINCTValue = DISTINCTValue | r.DayType;
                //=====================加入有全匹配的值=============================
                foreach (var kv in BigGua.AllMatchTypes)
                {
                    if (LessDC.ContainsKey(kv.Key) == false) LessDC[kv.Key] = true;//默认为初始为true

                    if ((kv.Key & r.DayType) != kv.Key && LessDC[kv.Key]) //循环中元素不命中则设置为false
                    {
                        LessDC[kv.Key] = false;

                    }

                }
                //=====================加入有全匹配的值=============================
            }
            foreach (var kv in LessDC)
            {
                if (LessDC[kv.Key] == false)//为true 才是全部匹配（命中）
                {
                    DISTINCTValue = (BigGuaGoodDayType)((ulong)DISTINCTValue - (ulong)(DISTINCTValue & kv.Key)); //不是全部匹配则去掉项
                }
            }


            foreach (var kv in BigGua.BigGuaGoodDayTypes)
            {
                if ((DISTINCTValue & kv.Key) == kv.Key)
                {
                    if (kv.Value.Score > score)
                    {
                        score = kv.Value.Score;//只用最高分值
                    }

                }


            }


            return score;
        }
    }

    /// <summary>
    /// 生成整局的摘要报告（用于日课列表快速预览）
    /// </summary>
    public readonly string SummaryDescription
    {
        get
        {
            if (!HasAnyFit) return "无直接合局 (平平)";
            return $"达成 {PairResults.Count} 组理气合局 | 综合指数: {TotalScore}";
        }
    }
}

public class BigGua : GuaClass
{
    /// <summary>
    /// 用于计算（非混合值的项与类）类型字典缓存
    /// </summary>
    public static readonly IReadOnlyDictionary<BigGuaGoodDayType, BigGuaGoodDayTypeCategory> BigGuaGoodDayTypes = BigGuaGoodDayType.All.GetEnumCategoryDC(true, true).ToDictionary(k => (BigGuaGoodDayType)k.Key, v => v.Value.ToObject<BigGuaGoodDayTypeCategory>());

    /// <summary>
    /// 用于计算全部匹配的类型的字典缓存
    /// </summary>
    public static readonly IReadOnlyDictionary<BigGuaGoodDayType, BigGuaGoodDayTypeCategory> AllMatchTypes = BigGuaGoodDayType.All.GetEnumCategoryDC(true, true).ToDictionary(k => (BigGuaGoodDayType)k.Key, v => v.Value.ToObject<BigGuaGoodDayTypeCategory>()).Where(t => t.Value.IsAllMatch).ToDictionary(k => k.Key, v => v.Value);

    /// <summary>
    /// 核心通用矩阵对校：对传入的任意一组空间与时间要素进行全排列/交叉两两碰撞
    /// </summary>
    /// <param name="elements">任意数量的堪舆要素集合</param>
    /// <param name="IsAllItemLink">是否全部有关联(但一卦纯清等不会关联)</param>
    /// <param name="findType">筛选类型</param>
    public static BigGuaEvaluationResult GetAllBigGuaFitResults(IEnumerable<GuaElement> elements, bool IsAllItemLink, BigGuaGoodDayType findType = BigGuaGoodDayType.All)
    {
        var results = new List<BigGuaFitResult>();
        var list = elements.ToList();

        // 双重循环：实现要素之间的“全排列网状碰撞”（A对B，A对C，B对C...）
        for (int i = 0; i < list.Count; i++)
        {

            for (int j = i + 1; j < list.Count; j++)
            {
                var source = list[i];

                var target = list[j];

                // 调用我们前面设计好的两两对校方法
                var RS = GetBigGuaFit(source.Gua, target.Gua, findType);

                // 只有存在合局的才记录下来（过滤掉无直接关系的杂气组合）
                if (RS != BigGuaGoodDayType.None)
                {

                    results.Add(new(source, target, RS));
                }
                else
                {
                    if (IsAllItemLink) return default;
                }
            }
        }


        return new BigGuaEvaluationResult(results, list);
    }



    /// <summary>
    /// 玄空大卦两两对碰获得结果
    /// </summary>
    /// <param name="g1">卦1</param>
    /// <param name="g2">卦2</param>
    /// <param name="FindType">要获得的结果</param>
    /// <returns></returns>
    public static BigGuaGoodDayType GetBigGuaFit(GuaClass g1, GuaClass g2, BigGuaGoodDayType FindType = BigGuaGoodDayType.All)
    {

        BigGuaGoodDayType RS = BigGuaGoodDayType.None;
        GuaFitType gft;
        var ftdc = FindType.GetEnumDict();
        int GuaQiSum = g1.GuaQi.GuaQiNumber + g2.GuaQi.GuaQiNumber;
        int GuaFateSum = g1.GuaFateNumValue + g2.GuaFateNumValue;

        //   List<string> sCN = ftdc.Keys.ToList();
        if (ftdc.Keys.Any(x => x.IndexOf("卦气") > -1))
        {
            //=======================获得卦气合==============================
            gft = GuaClass.GetGuaFit(g1.UpGua, g2.UpGua);
            if (gft != GuaFitType.None)
            {
                if (gft.HasFlag(GuaFitType.TongTu))//五十同途
                {

                    if (GuaQiSum == 5)
                    {
                        RS = RS | BigGuaGoodDayType.GuaQiFit5;
                    }
                    else if (GuaQiSum == 10)
                    {
                        RS = RS | BigGuaGoodDayType.GuaQiFit10;
                    }
                    else
                    {
                        RS = RS | BigGuaGoodDayType.GuaQiFit15;
                    }

                }
                else if (gft.HasFlag(GuaFitType.CiXiong)) //雌雄正配
                {
                    // RS = RS | BigGuaGoodDayType.GuaQiFitCiXiong;
                }
                else //合生成
                {
                    RS = RS | BigGuaGoodDayType.GuaQiFitShengCheng;
                }
            }
            else if (g1.GuaQi.GuaQiNumber == g2.GuaQi.GuaQiNumber)//纯清
            {
                RS = RS | BigGuaGoodDayType.GuaQiPure;
            }

            //=======================获得卦气合==============================

        }
        if (ftdc.Keys.Any(x => x.IndexOf("卦运") > -1))
        {

            //=======================获得卦运合==============================
            gft = g1.GetGuaFateFit(g2);
            if (gft != GuaFitType.None)
            {
                if (gft == GuaFitType.TongTu)//同途
                {


                    if (GuaFateSum == 5)
                    {
                        RS = RS | BigGuaGoodDayType.GuaFateFit5;
                    }
                    else if (GuaFateSum == 10)
                    {
                        RS = RS | BigGuaGoodDayType.GuaFateFit10;
                    }
                    else if (GuaFateSum == 15)
                    {
                        RS = RS | BigGuaGoodDayType.GuaFateFit15;
                    }


                }
                else//合生成
                {
                    RS = RS | BigGuaGoodDayType.GuaFateFitShengCheng;
                }
            }
            else if (g1.GuaFate == g2.GuaFate)//纯清
            {
                RS = RS | BigGuaGoodDayType.GuaFatePure;
            }

            if (g1.IsGuaFateExchange(g2)) //卦运相通
            {
                RS = RS | BigGuaGoodDayType.GuaFateXiangTong;
            }

        }


        //=======================获得卦运合==============================



        var ms = RS & FindType;


        if (g1.GuaFate == g2.GuaFate && g1.GuaQi.GuaQiNumber == g2.GuaQi.GuaQiNumber)
        {
            ms = ms | BigGuaGoodDayType.GuaPure; //一卦纯清
        }


        return ms;//过虑值 
    }



    public BigGua(int Index) : base(Index)
    {

    }
}
