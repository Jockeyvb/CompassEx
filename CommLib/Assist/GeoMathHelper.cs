using System;
using System.Collections.Generic;
using System.Text;

namespace CommLib.Assist;

/// <summary>
/// 角度转换类
/// </summary>
public static class GeoMathHelper
{
    /// <summary>
    /// 十进制度 -> 度分秒
    /// </summary>
    /// <param name="decimalDegrees"></param>
    /// <returns></returns>
    public static (int degrees, int minutes, double seconds) ToDms(double decimalDegrees)
    {
        int degrees = (int)decimalDegrees;
        double fractionalDegrees = Math.Abs(decimalDegrees) - Math.Abs(degrees);

        double totalMinutes = fractionalDegrees * 60;
        int minutes = (int)totalMinutes;

        double seconds = (totalMinutes - minutes) * 60;

        return (degrees, minutes, seconds);
    }

    /// <summary>
    /// 度分秒 -> 十进制度
    /// </summary>
    /// <param name="degrees"></param>
    /// <param name="minutes"></param>
    /// <param name="seconds"></param>
    /// <returns></returns>
    public static double ToDecimalDegrees(int degrees, int minutes, double seconds)
    {
        double sign = degrees < 0 ? -1 : 1;
        return sign * (Math.Abs(degrees) + (minutes / 60.0) + (seconds / 3600.0));
    }


    /// <summary>
    /// 2. 只有“度”和“分”（分可以带小数，例如 123度 30.5分）
    /// </summary>
    public static double ToDecimalDegrees(int degrees, double minutes)
    {
        double sign = degrees < 0 ? -1 : 1;
        return sign * (Math.Abs(degrees) + (minutes / 60.0));
    }

    /// <summary>
    /// 3. 只有“度”和“秒”（秒可以带小数，例如 123度 45.6秒）
    /// </summary>
    public static double ToDecimalDegrees(int degrees, float seconds)
    {
        double sign = degrees < 0 ? -1 : 1;
        return sign * (Math.Abs(degrees) + (seconds / 3600.0));
    }

    /// <summary>
    /// 4. 独立分/秒解析函数：把独立的分或秒转换为度数
    /// （适用于单独拿到了总分钟数或总秒数想转成度的场景）
    /// </summary>
    public static double MinutesToDegrees(double minutes) => minutes / 60.0;
    public static double SecondsToDegrees(double seconds) => seconds / 3600.0;

    /// <summary>
    /// 5. 进位规整函数：自动处理分、秒超出 60 进位的复杂情况
    /// （例如传入 123度, 65分, 75秒，会自动向上进位换算为正确度数）
    /// </summary>
    public static double ToDecimalDegreesNormalized(int degrees, int minutes, double seconds)
    {
        // 先把秒化为分
        double totalMinutes = minutes + (seconds / 60.0);
        // 再把分化为度
        double totalDegrees = degrees + (totalMinutes / 60.0);

        return totalDegrees;
    }

}
