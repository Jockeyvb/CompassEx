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

using AASharp;
using CommLib;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace CompassEx.Comm;

/// <summary>
/// 二十八宿层类型
/// </summary>
public enum CStar28Type
{
    None = 0,
    /// <summary>
    /// 开禧度
    /// </summary>
    KaiXi = 1,

    /// <summary>
    /// 时宪度
    /// </summary>
    ShiXian = 2,

    /// <summary>
    /// 当年度（天文）
    /// </summary>
    NowYear = 4

}


/// <summary>
/// 28宿运算结构
/// </summary>
public class StarData
{
    public string Name { get; set; }        // 宿名
    public string StarName { get; set; }    // 西方恒星名
    public double RA2000 { get; set; }      // J2000 赤经 (度, 0~360)
    public double Dec2000 { get; set; }     // J2000 赤纬 (度)
    public double PM_RA { get; set; }       // 赤经年自行 (度/年)
    public double PM_Dec { get; set; }      // 赤纬年自行 (度/年)
}



/// <summary>
/// 二十八星宿类
/// </summary>
public class Star28 : IEquatable<Star28>
{


    /// <summary>
    /// 28宿2000-01-01 12:00:00 基准数据(对中国时间是：2000-01-01 20:00:00，儒略日：JDB 2451545.0）
    /// </summary>
    public static readonly List<StarData> Star28Bases = new List<StarData>
    {
        // --- 东方青龙七宿 ---
        new StarData { Name = "角", StarName = "Alpha Virginis (Spica)", RA2000 = 201.2982, Dec2000 = -11.1613, PM_RA = -0.0000118, PM_Dec = -0.0000085 },
        new StarData { Name = "亢", StarName = "Kappa Virginis",       RA2000 = 213.2239, Dec2000 = -10.2739, PM_RA = -0.0000189, PM_Dec = -0.0000161 },
        new StarData { Name = "氐", StarName = "Alpha2 Librae",        RA2000 = 227.7196, Dec2000 = -16.0416, PM_RA = -0.0000267, PM_Dec = -0.0000189 },
        new StarData { Name = "房", StarName = "Pi Scorpii",           RA2000 = 239.7130, Dec2000 = -26.1141, PM_RA = -0.0000028, PM_Dec = -0.0000064 },
        new StarData { Name = "心", StarName = "Sigma Scorpii",        RA2000 = 245.3055, Dec2000 = -25.5928, PM_RA = -0.0000008, PM_Dec = -0.0000056 },
        new StarData { Name = "尾", StarName = "Mu1 Scorpii",          RA2000 = 252.9677, Dec2000 = -38.0473, PM_RA = -0.0000025, PM_Dec = -0.0000064 },
        new StarData { Name = "箕", StarName = "Gamma2 Sagittarii",    RA2000 = 271.4520, Dec2000 = -30.4241, PM_RA = -0.0000144, PM_Dec = -0.0000483 },

        // --- 北方玄武七宿 ---
        new StarData { Name = "斗", StarName = "Phi Sagittarii",       RA2000 = 281.4140, Dec2000 = -26.9908, PM_RA = +0.0000022, PM_Dec = -0.0000200 },
        new StarData { Name = "牛", StarName = "Beta Capricorni",      RA2000 = 305.2527, Dec2000 = -14.7814, PM_RA = +0.0000128, PM_Dec = +0.0000050 },
        new StarData { Name = "女", StarName = "Epsilon Aquarii",      RA2000 = 311.9190, Dec2000 = -9.4958,  PM_RA = +0.0000047, PM_Dec = -0.0000039 },
        new StarData { Name = "虚", StarName = "Beta Aquarii (Sadalsuud)", RA2000 = 322.8897, Dec2000 = -5.5712, PM_RA = +0.0000050, PM_Dec = -0.0000022 },
        new StarData { Name = "危", StarName = "Alpha Aquarii (Sadalmelik)", RA2000 = 331.4460, Dec2000 = -0.3199, PM_RA = +0.0000050, PM_Dec = -0.0000025 },
        new StarData { Name = "室", StarName = "Alpha Pegasi (Markab)",  RA2000 = 346.1902, Dec2000 = +15.2053, PM_RA = +0.0000167, PM_Dec = -0.0000114 },
        new StarData { Name = "壁", StarName = "Gamma Pegasi (Algenib)", RA2000 = 3.3089,   Dec2000 = +15.1836, PM_RA = +0.0000011, PM_Dec = -0.0000022 },

        // --- 西方白虎七宿 ---
        new StarData { Name = "奎", StarName = "Eta Andromedae (Mirach)", RA2000 = 17.4330,  Dec2000 = +47.2417, PM_RA = +0.0000228, PM_Dec = -0.0000139 },
        new StarData { Name = "娄", StarName = "Beta Arietis (Sheratan)",  RA2000 = 28.6600,  Dec2000 = +20.8080, PM_RA = +0.0000267, PM_Dec = -0.0000306 },
        new StarData { Name = "胃", StarName = "35 Arietis",           RA2000 = 40.8629,  Dec2000 = +27.7072, PM_RA = +0.0000208, PM_Dec = -0.0000075 },
        new StarData { Name = "昴", StarName = "17 Tauri (Electra)",   RA2000 = 56.2189,  Dec2000 = +24.1133, PM_RA = +0.0000056, PM_Dec = -0.0000125 },
        new StarData { Name = "毕", StarName = "Epsilon Tauri",        RA2000 = 67.1539,  Dec2000 = +19.1804, PM_RA = +0.0000300, PM_Dec = -0.0000106 },
        new StarData { Name = "觜", StarName = "Lambda Orionis (Meissa)", RA2000 = 83.7845, Dec2000 = +09.9342, PM_RA = -0.0000006, PM_Dec = -0.0000008 },
        new StarData { Name = "参", StarName = "Delta Orionis (Mintaka)", RA2000 = 83.0017, Dec2000 = -0.2991,  PM_RA = +0.0000003, PM_Dec = -0.0000003 },

        // --- 南方朱雀七宿 ---
        new StarData { Name = "井", StarName = "Mu Geminorum",         RA2000 = 95.7401,  Dec2000 = +22.5136, PM_RA = -0.0000200, PM_Dec = -0.0000247 },
        new StarData { Name = "鬼", StarName = "Theta Cancri",         RA2000 = 127.8988, Dec2000 = +18.0944, PM_RA = -0.0000106, PM_Dec = -0.0000042 },
        new StarData { Name = "柳", StarName = "Delta Hydrae",         RA2000 = 129.4142, Dec2000 = +05.7038, PM_RA = -0.0000092, PM_Dec = +0.0000008 },
        new StarData { Name = "星", StarName = "Alpha Hydrae (Alphard)",RA2000 = 141.8968, Dec2000 = -0.86587,PM_RA = -0.0000039, PM_Dec = +0.0000092 },
        new StarData { Name = "张", StarName = "Upsilon1 Hydrae",      RA2000 = 147.8695, Dec2000 = -14.8466, PM_RA = -0.0000033, PM_Dec = +0.0000022 },
        new StarData { Name = "翼", StarName = "Alpha Crateris",       RA2000 = 164.9436, Dec2000 = -18.2988, PM_RA = -0.0000128, PM_Dec = +0.0000042 },
        new StarData { Name = "轸", StarName = "Gamma Corvi",          RA2000 = 183.9515, Dec2000 = -17.5420, PM_RA = -0.0000439, PM_Dec = +0.0000053 }
    };
    /// <summary>
    /// 当年度数28宿（按传统排列）
    /// </summary>
    public static readonly Dictionary<string, double> Star28NowYearAngleDC = GetCurrentHsiuEclipticLongitudes(DateTime.Now.Year);
    /// <summary>
    /// 按当年度数排序的数列(按现代天文28宿排序，参宿已经在觜宿之前
    /// </summary>
    private static readonly List<(string ShortName, double Angle)> Star28NowYearAngleLS = Star28NowYearAngleDC.Select(x => (x.Key, x.Value)).OrderBy(x => x.Value).ToList();


    /// <summary>
    /// 计算指定年份下所有二十八宿距星的实时赤经度数（参宿会排在觜宿前面）
    /// 当年赤经的28宿与开禧岁错为50.2735秒，但开禧年（1205）赤道与当年2026年的赤道合算将超过75度
    /// </summary>
    /// <param name="targetYear"></param>
    /// <returns></returns>
    public static Dictionary<string, double> GetCurrentHsiuEclipticLongitudes(int targetYear)
    {
        var hsiuLongitudes = new Dictionary<string, double>();

        // 1. 确定目标年份的儒略日 (Julian Date)
        double targetJD = AASDate.DateToJD(targetYear, 1, 1, false);
        const double JD2000 = 2451545.0;

        // 计算从 2000.0 到目标年份所经过的年数 (T_years)
        double yearsElapsed = (targetJD - JD2000) / 365.25;

        // 2. 计算黄赤交角 (Epsilon)
        double T = (targetJD - 2451545.0) / 36525.0;
        double epsilon = 23.43929111 - (46.815 * T + 0.00059 * T * T - 0.001813 * T * T * T) / 3600.0;

        foreach (var star in Star28Bases)
        {


            // 1. 修正恒星自行
            double raCurrentDegrees = star.RA2000 + (star.PM_RA * yearsElapsed);
            double decCurrent = star.Dec2000 + (star.PM_Dec * yearsElapsed);

            double raInHours = raCurrentDegrees / 15.0;

            // 2. 正确调用岁差函数：(Alpha, Delta, JD0, JD)
            AAS2DCoordinate precessedCoord = AASPrecession.PrecessEquatorial(
                raInHours,     // Alpha (小时)
                decCurrent,    // Delta (度)
                JD2000,        // JD0 (初始历元 2000.0)
                targetJD       // JD (目标历元)
            );

            // 3. 获取岁差修正后的赤经并转为度数
            double finalRaDegrees = precessedCoord.X * 15.0;
            finalRaDegrees = (finalRaDegrees % 360.0 + 360.0) % 360.0;

            hsiuLongitudes[star.Name] = finalRaDegrees;
        }

        return hsiuLongitudes;
    }




    /// <summary>
    /// 二十八星宿全称
    /// </summary>
    public readonly static string[] Names = new string[28] { "角木蛟", "亢金龙", "氐土貉", "房日兔", "心月狐", "尾火虎", "箕水豹", "斗木獬", "牛金牛", "女土蝠", "虚日鼠", "危月燕", "室火猪", "壁水獝", "奎木狼", "娄金狗", "胃土彘", "昴日鸡", "毕月鸟", "觜火猴", "参水猿", "井木犴", "鬼金羊", "柳土獐", "星日马", "张月鹿", "翼火蛇", "轸水蚓" };

    //=========================开禧28宿角度范围=======================
    public readonly static CompassRangEX[] CRKaiXis = GetCRKaiXis();

    private static CompassRangEX[] GetCRKaiXis()
    {
        List<double> dAngles = new() {
            113.5932, 103.9836, 87.9672, 82.2914, 76.3861, 58.6448, 49.2813
            ,26.8583,19.9589,9.1171,0,344.2396,326.2425,316.6620
            ,298.8570,286.3254,271.2505,260.4539,244.2009,243.7089,234.3326
            ,204.5197,202.0535,188.7476,182.0961,164.5997,144.6409,126.1602
        };
        List<CompassRangEX> ls = new();
        for (int i = 0; i < dAngles.Count; i++)
        {
            CompassRangEX cr = default!;
            if (i == 0)
            {
                cr = new(dAngles[i], dAngles[dAngles.Count - 1]);
            }
            else
            {
                cr = new(dAngles[i], dAngles[i - 1]);
            }
            ls.Add(cr);
        }
        return ls.ToArray();

    }
    //=========================开禧28宿角度范围=======================

    //=========================时宪28宿角度范围=======================
    public readonly static CompassRangEX[] CRShiXians = GetCRShiXians();

    private static CompassRangEX[] GetCRShiXians()
    {
        List<double> dAngles = new() {
           103.175,92.5083,74.6083,69.8417,62.2917, 46.6917, 37.3583,
           13.5083, 5.825, 354.175, 344.1917, 324.075, 308.3917, 295.125
           , 283.6417, 270.6417, 257.625, 249.1417, 235.175, 223.625, 222.275,
            191.8583, 186.3583, 170.2583, 161.875, 143.8083, 126.8083, 113.7583
        };
        List<CompassRangEX> ls = new();
        for (int i = 0; i < dAngles.Count; i++)
        {
            CompassRangEX cr = default!;
            if (i == 0)
            {
                cr = new(dAngles[i], dAngles[dAngles.Count - 1]);
            }
            else
            {
                cr = new(dAngles[i], dAngles[i - 1]);
            }
            ls.Add(cr);
        }
        return ls.ToArray();

    }
    //=========================时宪28宿角度范围=======================



    /// <summary>
    /// 二十八星宿简称
    /// </summary>
    public readonly static string[] ShortNames = Names.Select(x => x.Substring(0, 1)).ToArray();

    /// <summary>
    /// 方位名称顺序
    /// </summary>
    public readonly static string[] DirectionNames = new string[4] { "东", "北", "西", "南" };

    /// <summary>
    /// 显示名称（小于5度的，则单名显示）
    /// </summary>
    public string DisplayText
    {
        get
        {
            string st = this.Name;
            if (Math.Abs(this.CRangeDegree.AngleRangeValue()) < 5)
            {
                st = this.ShortName;
            }
            return st;
        }
    }

    /// <summary>
    /// 28宿罗盘层类型
    /// </summary>
    public CStar28Type CType { get; init; }

    public Color TextColor { get => this.DisplayText.Length < 3 ? Color.Red : Color.Blue; }

    public string TextColorHex { get => this.TextColor.ToHex(false, false); }

    private CompassRangEX _CRangeDegree = default!;

    /// <summary>
    /// 默认为当年28宿天文度数（非开禧度）
    /// </summary>
    public CompassRangEX CRangeDegree
    {
        get
        {

            if (_CRangeDegree == null)
            {
                if (this.CType == CStar28Type.NowYear)//当代度
                {
                    int idx = Star28NowYearAngleLS.FindIndex(x => x.ShortName == this.ShortName);


                    var dStart = Star28NowYearAngleLS[idx].Angle;

                    int NextIdx = idx == Star28NowYearAngleLS.Count() - 1 ? 0 : idx + 1;

                    var dEnd = Star28NowYearAngleLS[NextIdx].Angle;


                    CompassRangEX cr = new CompassRangEX(dStart, dEnd);
                    _CRangeDegree = cr;
                }
                else if (this.CType == CStar28Type.KaiXi)//开禧度
                {
                    CompassRangEX cr = CRKaiXis[this.Index];
                    _CRangeDegree = cr;
                }
                else if (this.CType == CStar28Type.ShiXian)//时宪度
                {
                    CompassRangEX cr = CRShiXians[this.Index];
                    _CRangeDegree = cr;
                }


            }


            return _CRangeDegree;


        }
    }

    private FiveAttr _FiveAttr = default!;
    /// <summary>
    /// 二十八宿五行
    /// </summary>
    public FiveAttr FiveAttr
    {
        get
        {
            if (_FiveAttr == null!)
            {

                if (this.Name.IndexOf("日") > -1 || this.Name.IndexOf("月") > -1)
                {
                    _FiveAttr = new FiveAttr("火");
                }
                else
                {
                    _FiveAttr = new FiveAttr(this.Name.Substring(1, 1));
                }
            }

            return _FiveAttr;

        }
    }
    /// <summary>
    /// 方位五行
    /// </summary>
    public FiveAttr DirectionFiveAttr { get => FiveAttr.GetDirectionFiveAttr(this.DirectionName); }
    /// <summary>
    /// 二十八宿方位全称
    /// </summary>
    public string DirectionFullName { get => this.DirectionName + "方七宿"; }
    /// <summary>
    /// 二十八宿方位名称
    /// </summary>
    public string DirectionName { get => DirectionNames[this.Index / 7]; }
    /// <summary>
    /// 二十八宿索引
    /// </summary>
    public int Index { get; init; }
    /// <summary>
    /// 二十八宿名称
    /// </summary>
    public string Name { get => Names[this.Index]; }
    /// <summary>
    /// 二十八宿简称
    /// </summary>
    public string ShortName { get => ShortNames[this.Index]; }



    public Star28(string shortName, CStar28Type CType = CStar28Type.KaiXi) : this(ShortNames.IndexOf(shortName))
    {

    }

    [JsonConstructor]
    public Star28([JsonProperty(nameof(Index))] int index, CStar28Type CType = CStar28Type.KaiXi)
    {
        if (index < 0 || index >= Names.Length) throw new ArgumentOutOfRangeException(nameof(index));

        this.Index = index;
        this.CType = CType;
    }


    /// <summary>
    /// 28宿现代（当年）天文偏移度数层字典
    /// </summary>
    /// <returns></returns>
    public static Dictionary<CompassRangEX, Star28> GetAllStar28sDC(CStar28Type CType)
    {
        Dictionary<CompassRangEX, Star28> dc = new();

        for (int i = 0; i < Names.Length; i++)
        {
            Star28 star = new Star28(i, CType);
            dc.Add(star.CRangeDegree, star);
        }
        return dc;

    }




    public override string ToString()
    {

        return this.Name;
    }


    #region 显式实现对比、运算符和Key 方法
    // 1. 一般的 Equals(object)，內部可以轉型並利用顯式介面來比對
    public override bool Equals(object obj)
    {
        if (obj is Star28 other)
        {
            return ((IEquatable<Star28>)this).Equals(other);
        }
        return false;
    }

    // 2. 顯式實作 IEquatable<LocClass>.Equals
    bool IEquatable<Star28>.Equals(Star28 other)
    {
        // 檢查是否為 null
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;

        // 使用 string 的比較方式（考慮大小寫或 null 的防禦）
        return string.Equals(this.Name, other.Name, StringComparison.Ordinal);
    }

    // 3. 務必配合 Name 計算 HashCode
    public override int GetHashCode()
    {
        // 若 Name 可能為 null，可以用 HashCode.Combine 或字串自身的 GetHashCode
        return Name != null ? Name.GetHashCode() : 0;
    }

    // 4. (選用) 重載 == 與 != 運算子，建議透過介面轉型來呼叫
    public static bool operator ==(Star28 left, Star28 right)
    {
        if (left is null) return right is null;
        return ((IEquatable<Star28>)left).Equals(right);
    }

    public static bool operator !=(Star28 left, Star28 right)
    {
        return !(left == right);
    }


    #endregion
}


