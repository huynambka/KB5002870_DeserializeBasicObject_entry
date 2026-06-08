using System;
using System.Collections.Generic;
using System.Reflection;

namespace Cobalt.Reflection;

public static class CacheEnumAttribute<TEnum, TAttribute> where TEnum : struct where TAttribute : Attribute
{
	private static readonly Dictionary<TEnum, TAttribute> Dictionary;

	public static bool TryGetAttribute(TEnum id, out TAttribute attribute)
	{
		return Dictionary.TryGetValue(id, out attribute);
	}

	static CacheEnumAttribute()
	{
		Dictionary = new Dictionary<TEnum, TAttribute>();
		FieldInfo[] fields = typeof(TEnum).GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			TAttribute singleCustomAttribute = GetAttribute.GetSingleCustomAttribute<TAttribute>(fieldInfo);
			if (singleCustomAttribute != null)
			{
				Dictionary.Add((TEnum)fieldInfo.GetRawConstantValue(), singleCustomAttribute);
			}
		}
	}
}
