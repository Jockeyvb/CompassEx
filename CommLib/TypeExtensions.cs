using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace CommLib;


public static class TypeExtensions
{
    /// <summary>
    /// Type扩展：获取可空值类型属性
    /// </summary>
    /// <param name="type">实体类型</param>
    /// <param name="IsNotHadValue">true=仅取出【值为null（未赋值）】的可空属性；false=取出全部可空属性</param>
    /// <param name="entity">实体实例，IsNotHadValue=true时必填</param>
    public static List<PropertyInfo> GetIsNullableProps(this Type type, bool IsNotHadValue = true, object entity = null)
    {
        if (type == null) throw new ArgumentNullException(nameof(type));

        var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => Nullable.GetUnderlyingType(p.PropertyType) != null);

        // false：返回全部可空属性，不需要判断值
        if (!IsNotHadValue)
        {
            return props.ToList();
        }

        // true：要判断是否为null，必须传entity
        if (entity == null)
            throw new ArgumentException("IsNotHadValue = true 时必须传入实体实例");

        // 筛选：值为null（未设置）的可空属性
        return props.Where(p => p.GetValue(entity) == null).ToList();
    }

    /// <summary>
    /// object简写扩展，直接entity.GetIsNullableProps
    /// </summary>
    /// <param name="entity">实体对象</param>
    /// <param name="IsNotHadValue">true=仅取未赋值(null)的可空属性；false=全部可空属性</param>
    public static List<PropertyInfo> GetIsNullableProps(this object entity, bool IsNotHadValue = true)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        return entity.GetType().GetIsNullableProps(IsNotHadValue, entity);
    }

    public static bool IsNullableType(this Type type)
    {
        return Nullable.GetUnderlyingType(type) != null;
    }

    public static Type? GetNullableUnderlyingType(this Type type)
    {
        return Nullable.GetUnderlyingType(type);
    }
}