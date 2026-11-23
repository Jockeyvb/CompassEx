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
using CompassEx.Gua;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

using tyme.culture.nine;

namespace CompassEx.Comm

{




    /// <summary>
    /// 表示三元64卦中所临卦的卦爻纳甲信息（采用京房纳甲体系）。
    /// </summary>
    /// <remarks>
    /// <para>本结构体用于记录六爻预测或易学计算中，具体某一个爻位的核心属性。</para>
    /// <para>包含了爻位索引、对应的六亲关系、天干地支（纳甲）信息，以及该爻位下可能隐藏的<b>伏神六亲</b>信息。</para>
    /// </remarks>  
    public struct PlaceYaosJFNaJiaType
    {
        /// <summary>
        /// 获取或设置所临爻的位置索引。
        /// </summary>
        /// <value>
        /// 爻位索引范围为 <c>0</c> 到 <c>5</c>。
        /// <list type="bullet">
        /// <item><description><c>0</c>：初爻（最下方）</description></item>
        /// <item><description><c>1</c>：二爻</description></item>
        /// <item><description><c>2</c>：三爻</description></item>
        /// <item><description><c>3</c>：四爻</description></item>
        /// <item><description><c>4</c>：五爻</description></item>
        /// <item><description><c>5</c>：上爻（最上方）</description></item>
        /// </list>
        /// </value>
        public int PlaceYao { get; set; }

        /// <summary>
        /// 获取或设置所临爻的六亲属性（此爻位显现的“飞神”六亲）。
        /// </summary>
        /// <value>
        /// 包含父母、兄弟、子孙、妻财、官鬼等六亲枚举值。
        /// </value>
        /// <seealso cref="SixRelativeClass"/>
        public SixRelativeClass SixRelative { get; set; }

        /// <summary>
        /// 获取或设置所临爻的纳甲干支（天干地支）。
        /// </summary>
        /// <value>
        /// 存储该爻位依据京房纳甲规则所配的天干与地支。
        /// </value>
        /// <seealso cref="SkyLoc"/>
        public SkyLoc SkyLoc { get; set; }

        /// <summary>
        /// 获取或设置该爻位下隐藏的伏神六亲属性数组。
        /// </summary>
        /// <value>
        /// 一个 <see cref="SixRelativeClass"/> 枚举数组，代表本爻（飞神）下方所伏藏的六亲。
        /// <list type="bullet">
        /// <item><description>若当前爻位无伏神，该属性可为 <see langword="null"/> 或空数组。</description></item>
        /// <item><description>在常规京房易学中通常至多 1 个伏神，但在特定排卦或三元盘复合算法中允许存在多个伏神（多伏情况）。</description></item>
        /// </list>
        /// </value>
        /// <remarks>
        /// 易学中，当本卦（用卦）缺某六亲时，需去首卦（本宫八纯卦）对应的爻位寻找。此时本卦的爻称为“飞神”，找出来的本宫卦六亲即为“伏神”，伏于飞神之下。
        /// </remarks>
        /// <seealso cref="SixRelativeClass"/>
        public SixRelativeClass HideRelative { get; set; }



    }





    /// <summary>
    /// 罗盘上的对应类型
    /// </summary>
    public enum CompassObjType : ulong
    {
        /// <summary>
        /// 默认为无
        /// </summary>
        [Description("无")]
        None = 0,

        /// <summary>
        /// 先天八卦
        /// </summary>
        [Description("先天八卦"), Category("{ TargetTypeName:'GuaSubClass', level: 100, group: '八卦,三合，三元',LayerHeight:80,FontSize:50,TextPropRef:'$this.Symbol;',Bold:true,RadiusOffset:12}")]
        BeforeGuaSub = 1,
        /// <summary>
        /// 后天八卦
        /// </summary>
        [Description("后天八卦"), Category("{TargetTypeName:'GuaSubClass' ,level:200, group: '八卦,三合，三元',LayerHeight:80,FontSize:50}")]
        AfterGuaSub = BeforeGuaSub * 2,



        /// <summary>
        /// 地盘六十四卦
        /// </summary>
        [Description("地盘六十四卦"), Category("{ TargetTypeName:'GuaClass', level:600, group: '六十四卦,三元',AutoEnter:true,FontSize:50,FontSize1:40 }")]
        AfterGua = AfterGuaSub * 2,



        /// <summary>
        /// 天盘六十四卦
        /// </summary>
        [Description("天盘六十四卦"), Category("{TargetTypeName:'GuaClass',level:700, group: '六十四卦,三元',AutoEnter:true,FontSize:50,FontSize1:40 }")]
        BeforeGua = AfterGua * 2,

        [Description("三元地盘二十四山"), Category("{TargetTypeName:'CHill',level:300,FontSize:50, group: '二十四山,三元'}")]
        C3YCHill = BeforeGua * 2,


        /// <summary>
        /// 地盘二十四山
        /// </summary>
        [Description("地盘二十四山"), Category("{TargetTypeName:'CHill',level:300,FontSize:50, group: '二十四山,三合'}")]
        CHill = C3YCHill * 2,

        /// <summary>
        /// 二十四天星
        /// </summary>

        [Description("二十四天星(地盘)"), Category("{TargetTypeName:'SkyStar24',LayerHeight:30,level:305,FontSize:30, group: '二十四山,三合,三元'}")]
        SkyStar24 = CHill * 2,



        /// <summary>
        /// 人盘二十四山
        /// </summary>
        [Description("人盘二十四山"), Category("{TargetTypeName:'CHill',level:400,FontSize:50, group: '二十四山,三合,三元'}")]
        RHill = SkyStar24 * 2,


        /// <summary>
        /// 人盘二十四山
        /// </summary>
        [Description("二十四天星(人盘)"), Category("{TargetTypeName:'SkyStar24',level:405,LayerHeight:30,FontSize:30, group: '二十四山,三合'}")]
        RSkyStar24 = RHill * 2,



        /// <summary>
        /// 天盘二十四山
        /// </summary>
        [Description("天盘二十四山"), Category("{TargetTypeName:'CHill',level:500,FontSize:50, group: '二十四山,三合'}")]
        SHill = RSkyStar24 * 2,





        /// <summary>
        /// 天盘六十四卦卦运
        /// </summary>
        [Description("天盘六十四卦卦运"), Category("{TargetTypeName:'GuaClass',level:720, group: '六十四卦,三元',LayerHeight:30,FontSize:25,TextScaleX:1.5,TextPropRef:'$this.GuaFate;',TextColor:'#ffff0000',Bold:true}")]
        BeforeGuaFate = SHill * 2,

        /// <summary>
        /// 天盘六十四卦384爻
        /// </summary>
        [Description("天盘六十四卦384爻"), Category("{TargetTypeName:'CGuaYao',level:725, group: '六十四卦,三元',LayerHeight:30,FontSize:16,TextPropRef:'$this.ShortName;'}")]
        CGuaBeforeYao = BeforeGuaFate * 2,

        /// <summary>
        /// 抽爻换象吉爻符号
        /// </summary>
        [Description("天盘抽爻换象吉爻符号"), Category("{TargetTypeName:'CGuaYao',level:726, group: '六十四卦,三元',LayerHeight:30,FontSize:15,TextColor:'#ffff0000',TextPropRef:'$this.GoodSymbol;',AngleOffsetPropRef:'$this.GoodSymbolAngleOffset;'}")]
        CGuaBeforeYaoSymbol = CGuaBeforeYao * 2,


        /// <summary>
        /// 天盘六十四卦384爻六亲
        /// </summary>
        [Description("天盘六十四卦384爻六亲"), Category("{TargetTypeName:'CGuaYao',level:727, group: '六十四卦,三元',LayerHeight:30,FontSize:18,TextPropRef:'$this.SixRelative.ShortName;'}")]
        CGuaBeforeYaoSixRelative = CGuaBeforeYaoSymbol * 2,



        /// <summary>
        /// 天盘六十四卦卦气
        /// </summary>
        [Description("天盘六十四卦卦气"), Category("{TargetTypeName:'GuaClass',level:680, group: '六十四卦,三元' ,LayerHeight:30,FontSize:20,TextPropRef:'$this.GuaQi.GuaQiNumber.toString() + $this.GuaQi.FiveAttr.Name;' }")]
        BeforeGuaQi = CGuaBeforeYaoSixRelative * 2,



        /// <summary>
        /// 地盘六十四卦卦运
        /// </summary>
        [Description("地盘六十四卦卦运"), Category("{TargetTypeName:'GuaClass',level:620, group: '六十四卦,三元',LayerHeight:30,FontSize:25,TextScaleX:1.5,TextPropRef:'$this.GuaFate;' ,TextColor:'#ffff0000',Bold:true}")]
        AfterGuaFate = BeforeGuaQi * 2,


        /// <summary>
        /// 地盘六十四卦384爻
        /// </summary>
        [Description("地盘六十四卦384爻"), Category("{TargetTypeName:'CGuaYao',level:625, group: '六十四卦,三元',LayerHeight:30,FontSize:16,TextPropRef:'$this.ShortName;'}")]
        CGuaAfterYao = AfterGuaFate * 2,




        /// <summary>
        /// 抽爻换象吉爻符号
        /// </summary>
        [Description("地盘抽爻换象吉爻符号"), Category("{TargetTypeName:'CGuaYao',level:626, group: '六十四卦,三元',LayerHeight:30,FontSize:15,TextColor:'#ffff0000',TextPropRef:'$this.GoodSymbol;',AngleOffsetPropRef:'$this.GoodSymbolAngleOffset;'}")]
        CGuaAfterYaoSymbol = CGuaAfterYao * 2,




        /// <summary>
        /// 地盘六十四卦384爻六亲
        /// </summary>
        [Description("地盘六十四卦384爻六亲"), Category("{TargetTypeName:'CGuaYao',level:627, group: '六十四卦,三元',LayerHeight:30,FontSize:18,TextPropRef:'$this.SixRelative.ShortName;'}")]
        CGuaAfterYaoSixRelative = CGuaAfterYaoSymbol * 2,



        /// <summary>
        /// 地盘六十四卦卦气
        /// </summary>
        [Description("地盘六十四卦卦气"), Category("{TargetTypeName:'GuaClass',level:580, group:'六十四卦,三元' ,LayerHeight:30,FontSize:20,TextPropRef:'$this.GuaQi.GuaQiNumber.toString() + $this.GuaQi.FiveAttr.Name;' }")]
        AfterGuaQi = CGuaAfterYaoSixRelative * 2,




        /// <summary>
        /// 八方宫位（正北、东北、正东、东南、正南、西南、正西、西北、中宫）
        /// </summary>
        [Description("宫位"), Category("{level:900, group: '八方宫位'}")]
        AreaDirection = AfterGuaQi * 2,



        /// <summary>
        /// 天干反复黄泉
        /// </summary>
        [Description("天干反复黄泉"), Category("{TargetTypeName:'RepeatedlyYellowWater' ,level:220, group:'三合' ,LayerHeight:30,FontSize:20}")]
        RepeatedlyYellowWater = AreaDirection * 2,

        /// <summary>
        /// 八煞黄泉
        /// </summary>
        [Description("八煞黄泉"), Category("{TargetTypeName:'EightShaYellowWater',level:210, group:'三合' ,LayerHeight:30,FontSize:25,Bold:true}")]
        EightShaYellowWater = RepeatedlyYellowWater * 2,


        [Description("八路黄泉(白虎煞)"), Category("{TargetTypeName:'EightRouterYellowWater',level:220, group:'三合' ,LayerHeight:30,FontSize:25}")]
        EightRouterYellowWater = EightShaYellowWater * 2,



        /// <summary>
        /// 九星
        /// </summary>
        [Description("九星"), Category("{TargetTypeName:'NineStarFourWall',level:230, group:'三合' ,LayerHeight:30,FontSize:25,Bold:true}")]
        NineStarFourWall = EightRouterYellowWater * 2,

        /// <summary>
        /// 劫煞取用
        /// </summary>
        [Description("劫煞取用"), Category("{TargetTypeName:'JieSha3H',level:310, group:'三合' ,LayerHeight:40,FontSize:30 }")]
        JieSha3H = NineStarFourWall * 2,

        /// <summary>
        /// 穿山七十二龙
        /// </summary>
        [Description("穿山七十二龙"), Category("{TargetTypeName:'ChuanShan72',level:320, group:'三合' ,LayerHeight:60,FontSize1:25,AutoEnter:true }")]
        ChuanShan72 = JieSha3H * 2,



        [Description("平分透地六十龙"), Category("{TargetTypeName:'AverageTouDi60',level:330, group:'三合' ,LayerHeight:30,FontSize:25 }")]
        AverageTouDi60 = ChuanShan72 * 2,


        [Description("平分透地六十龙纳音五行"), Category("{TargetTypeName:'SkyLocNaYin',level:333, group:'三合' ,LayerHeight:30,FontSize:25,TextPropRef:'$this.FiveAttr.Name' }")]
        AverageTouDi60SkyLocNaYin = AverageTouDi60 * 2,





        [Description("管山禽持世宿"), Category("{TargetTypeName:'SkyLocStar28',level:335, group:'三合' ,LayerHeight:30,FontSize:28,TextScaleX:1.3 }")]
        SkyLocStar28 = AverageTouDi60SkyLocNaYin * 2,

        [Description("二十四节气（太阳到山盘）"), Category("{TargetTypeName:'Term24',level:340, group:'三合,三元' ,LayerHeight:30,FontSize:25,BGColor:'#80FAEBD7'}")]
        SunTerm24 = SkyLocStar28 * 2,


        [Description("二十四节气（太阴到山盘）"), Category("{TargetTypeName:'Term24',level:350, group:'三合' ,LayerHeight:30,FontSize:25,BGColor:'#80DCDCDC'}")]
        MoonTerm24 = SunTerm24 * 2,



        [Description("地盘120分金"), Category("{TargetTypeName:'FenJin120',level:338, group:'三合' ,LayerHeight:60,FontSize1:25,AutoEnter:true,TextPropRef:'$this.IsGood?$this.Name:\"\";' }")]
        CFenJin120 = MoonTerm24 * 2,


        [Description("人盘120分金"), Category("{TargetTypeName:'FenJin120',level:410, group:'三合' ,LayerHeight:60,FontSize1:25,AutoEnter:true,TextPropRef:'$this.IsGood?$this.Name:\"\";' }")]
        RFenJin120 = CFenJin120 * 2,

        [Description("天盘120分金"), Category("{TargetTypeName:'FenJin120',level:510, group:'三合' ,LayerHeight:60,FontSize1:25,AutoEnter:true,TextPropRef:'$this.IsGood?$this.Name:\"\";' }")]
        SFenJin120 = RFenJin120 * 2,




        /// <summary>
        /// 二十八星宿(开禧度)
        /// </summary>
        [Description("二十八星宿(开禧度)"), Category("{level:800, group: '星宿,三合,三元'}")]
        Star28 = SFenJin120 * 2,

        /// <summary>
        /// 二十八星宿(当年度)
        /// </summary>
        [Description("二十八星宿(当年度)"), Category("{level:830, group: '星宿,三合,三元',LayerHeight:30,FontSize:25,TextPropRef:'$this.DisplayText;' ,BoldPropRef:'$this.CRangeDegree.AngleRangeValue()<5?true:false;' }")]
        Star28NowYear = Star28 * 2,

        /// <summary>
        /// 二十八星宿(开禧度)
        /// </summary>
        [Description("二十八星宿(开禧度)"), Category("{level:820, group: '星宿,三合',LayerHeight:30,FontSize:25,TextPropRef:'$this.DisplayText;'  ,BoldPropRef:'$this.CRangeDegree.AngleRangeValue()<5?true:false;' }")]
        Star28KaiXi = Star28NowYear * 2,

        /// <summary>
        /// 二十八星宿(时宪度)
        /// </summary>
        [Description("二十八星宿(时宪度)"), Category("{level:810, group: '星宿,三元',LayerHeight:30,FontSize:25,TextPropRef:'$this.DisplayText;'  ,BoldPropRef:'$this.CRangeDegree.AngleRangeValue()<5?true:false;' }")]
        Star28ShiXian = Star28KaiXi * 2,


        /// <summary>
        /// 七运飞星(包括下卦和替卦)动态层
        /// </summary>
        [Description("七运飞星"), Category("{level:640, group: '飞星,三元',LayerHeight:100,FontSize:13 , Bold:true , IsDynamicSelectObj:true ,TextScaleX:2.0,DrawLayerObjType:1,TextPropRef:'$this.FlyStarCompassText;' }")]
        FlyStarAreaCompass7Fate = Star28ShiXian * 2,


        /// <summary>
        /// 八运飞星(包括下卦和替卦)动态层
        /// </summary>
        [Description("八运飞星"), Category("{level:641, group: '飞星,三元',LayerHeight:100,FontSize:13,Bold:true , IsDynamicSelectObj:true ,TextScaleX:2.0,DrawLayerObjType:1,TextPropRef:'$this.FlyStarCompassText;' }")]
        FlyStarAreaCompass8Fate = FlyStarAreaCompass7Fate * 2,

        /// <summary>
        /// 当前元运飞星(包括下卦和替卦)动态层
        /// </summary>
        [Description("当前元运飞星"), Category("{level:645, group: '飞星,三元',LayerHeight:100,FontSize:13 , Bold:true , IsDynamicSelectObj:true ,TextScaleX:2.0,DrawLayerObjType:1,TextPropRef:'$this.FlyStarCompassText;' }")]
        FlyStarAreaCompassNow = FlyStarAreaCompass8Fate * 2,





        /// <summary>
        /// 全部
        /// </summary>
        [Description("全部"), Category("{level:9999}")]
        All = ulong.MaxValue


    }

    /// <summary>
    /// 用于封装和标识罗盘对象的元数据及其实例的结构体。
    /// </summary>
    /// <remarks>
    /// 该结构体主要用于多类型罗盘数据块的统一存储（例如存入 <see cref="System.Collections.Generic.List{T}"/>），
    /// 它将罗盘对象的中文名称、运行时类型、实例引用以及所对应的角度范围（<see cref="CompassRangEX"/>）打包在一起，
    /// 并提供安全的类型分发与转换机制。
    /// </remarks>
    public struct CompassObjStru
    {
        /// <summary>
        /// 罗盘上的对应类型
        /// </summary>
        public CompassObjType CObjType;

        /// <summary>
        /// 罗盘对象的类型中文名称。
        /// </summary>
        /// <value>
        /// 例如：“先天八卦”、“后天八卦”、“天盘64卦、地盘64卦”等描述性文本。
        /// </value>
        public string ObjTypeCNName;

        /// <summary>
        /// 对应罗盘对象名称
        /// </summary>
        /// <value>
        /// 例如：“乾”、“姤”、“子”等描述性文本。
        /// </value>
        public string Name;
        /// <summary>
        /// 罗盘对象的运行时类型。
        /// </summary>
        /// <value>
        /// 存储该对象实例对应的真实 <see cref="Type"/> 信息。
        /// </value>
        public Type ObjType;

        /// <summary>
        /// 罗盘对象的底层实例引用。
        /// </summary>
        /// <value>
        /// 实际的业务对象（已被装箱为 <see cref="object"/>），使用时建议通过 <see cref="ToObject{T}(out T)"/> 安全转型。
        /// </value>
        public object Obj;

        /// <summary>
        /// 罗盘对象所涵盖的角度范围。
        /// </summary>
        /// <value>
        /// 一个 <see cref="CompassRangEX"/> 实例，用于判定特定度数是否属于当前罗盘节点。
        /// </value>
        public CompassRangEX CRDegree;

        /// <summary>
        /// 将内部的 <see cref="Obj"/> 安全转换为指定的泛型类型，支持类型自动推导。
        /// </summary>
        /// <typeparam name="T">期望转换的目标输出类型。</typeparam>
        /// <param name="result">输出参数。如果转换成功，则返回转型后的 <typeparamref name="T"/> 类型实例；如果转换失败，则返回该类型的默认值（<see langword="default"/>）。</param>
        /// <returns>
        /// 如果 <see cref="Obj"/> 不为 <see langword="null"/> 且其类型兼容于 <typeparamref name="T"/>，则返回 <see langword="true"/>；否则返回 <see langword="false"/>。
        /// </returns>
        /// <remarks>
        /// 此方法内部使用 <see cref="Type.IsAssignableFrom(Type)"/> 进行安全的类型继承链检查。
        /// 采用 <see langword="out"/> 关键字设计，使得外部调用时可以通过 <c>out var</c> 语法省略泛型参数的具体书写，提高代码可读性。
        /// </remarks>
        /// <example>
        /// <code>
        /// CompassObjType item = GetCompassData();
        /// 
        /// // 利用 out var 特性，外部无需显式书写 &lt;GuaSubClass&gt;
        /// if (item.ToObject(out GuaSubClass GuaObj))
        /// {
        ///     // 转换成功，直接使用强类型变量 GuaObj
        ///     Console.WriteLine($"成功获取到郭氏对象，名称为: {GuaObj.Name}");
        /// }
        /// else
        /// {
        ///     Console.WriteLine("类型不匹配或对象为空。");
        /// }
        /// </code>
        /// </example>
        public bool ToObject<T>(out T result)
        {
            // 检查实例是否不为空，且外部的目标类型 T 是否可以由当前的 ObjType 赋值（支持父类/接口兼容）
            if (this.Obj != null && typeof(T).IsAssignableFrom(this.ObjType))
            {
                result = (T)this.Obj;
                return true;
            }

            // 类型不匹配或对象为空时，清空返回参数并返回失败标记
            result = default;
            return false;
        }



    }


    /// <summary>
    /// 是否为真实年(龄),0为立春后，1立春前
    /// </summary>
    public enum FactYearEnum : uint
    {

        /// <summary>
        /// 立春后
        /// </summary>
        SpringAfter = 0,
        /// <summary>
        /// 立春前
        /// </summary>
        SpringBefore = 1,

    }


    public static class Defined
    {

        /// <summary>
        /// 全局缓存罗盘对象模板类字典
        /// </summary>
        public static readonly Dictionary<CompassObjType, JObject> CompassObjTypeJSONDC = CompassObjType.All.GetEnumCategoryDC().ToDictionary(x => (CompassObjType)x.Key, y => y.Value);


        /// <summary>
        /// 太极符号
        /// </summary>
        public static readonly string TaiChiSymbol = "\u262F";  //太极图



        public readonly static String[] CNMonthName = { "正", "二", "三", "四", "五", "六", "七", "八", "九", "十", "冬", "腊" };//十二个月名称
        public readonly static String[] CNLocTwelve = { "建", "除", "满", "平", "定", "执", "破", "危", "成", "收", "开", "闭" };//地支十二决
        public readonly static String[] CNDayName = { "一", "二", "三", "四", "五", "六", "七", "八", "九", "十", "十一", "十二", "十三", "十四", "十五", "十六", "十七", "十八", "十九", "二十", "廿一", "廿二", "廿三", "廿四", "廿五", "廿六", "廿七", "廿八", "廿九", "三十" };//农历的日期

        public readonly static String[] Star = { "角木蛟", "亢金龙", "氐土貉", "房日兔", "心月狐", "尾火虎", "箕水豹", "斗木獬", "牛金牛", "女土蝠", "虚日鼠", "危月燕", "室火猪", "壁水貐", "奎木狼", "娄金狗", "胃土雉", "昴日鸡", "毕月乌", "觜火猴", "参水猿", "井木犴", "鬼金羊", "柳土獐", "星日马", "张月鹿", "翼火蛇", "轸水蚓" };
        //二十八宿
        public readonly static String[] GoodDays = { "青龙", "明堂", "金匮", "天德", "玉堂", "司命", "天乙", "日合", "日禄", "喜神", "日马", "日建", "天官", "宝光", "福星" };
        public readonly static String[] BadDays = { "天刑", "朱雀", "白虎", "天牢", "玄武", "勾陈", "日破", "不遇", "日刑", "旬空", "路空", "日害" };

        //壬辰年＝虚日鼠 戊申月＝昴日鸡

        /// <summary>
        /// 24节气
        /// </summary>
        public readonly static string[] SeasonNames = { "立春", "雨水", "惊蛰", "春分", "清明", "谷雨", "立夏", "小满", "芒种", "夏至", "小暑", "大暑", "立秋", "处暑", "白露", "秋分", "寒露", "霜降", "立冬", "小雪", "大雪", "冬至", "小寒", "大寒" };


        /// <summary>
        /// 十二日建
        /// </summary>
        public readonly static string[] DayBuilds = { "建", "除", "满", "平", "定", "执", "破", "危", "成", "收", "开", "闭" };


        /// <summary>
        /// 天赦日
        /// </summary>
        public readonly static string[] SkyPardonDays = { "戊寅", "甲午", "戊申", "甲子" };

        /// <summary>
        /// 四废日
        /// </summary>
        public readonly static string[] FourScrapDays = { "庚申,辛酉", "壬子,癸亥", "甲寅,乙卯", "丙午,丁巳" };

        /// <summary>
        /// 十恶大败日
        /// </summary>
        /// 庚戌年见甲辰日，辛亥年见乙巳日，壬寅年见丙申日，癸巳年见丁亥日，甲戌年见庚辰日，甲辰年见戊戌日，乙亥年见辛巳日，乙未年见己丑日，丙寅年见壬申日，丁巳年见癸亥日。
        public readonly static string[] TenDefeatDays = { "庚戌=甲辰", "辛亥=乙巳", "壬寅=丙申", "癸巳=丁亥", "甲戌=庚辰", "甲辰=戊戌", "乙亥=辛巳", "乙未=己丑", "丙寅=壬申", "丁巳=癸亥" };
        /// <summary>
        /// 十灵日
        /// </summary>
        public readonly static string[] TenSpiritDays = { "甲辰", "乙亥", "丙辰", "丁酉", "戊午", "庚戌", "庚寅", "辛亥", "壬寅", "癸未" };
    }
}
