using System;
using System.Collections.Generic;

namespace AbsBlobStore;

public static class TypeExtensions
{
	public static bool IsDerivedFrom(this Type type, Type derivedFrom)
	{
		return derivedFrom.IsAssignableFrom(type);
	}

	public static bool IsDerivedFrom<TDerivedFrom>(this Type type)
	{
		return typeof(TDerivedFrom).IsAssignableFrom(type);
	}

	public static TTo As<TTo>(this object from, ErrorCodes errorValue) where TTo : class
	{
		TTo val = from as TTo;
		if (from != null && val == null)
		{
			throw new ErrorException(errorValue);
		}
		return val;
	}

	public static void AddRange<TItem>(this IList<TItem> list, IEnumerable<TItem> items)
	{
		foreach (TItem item in items)
		{
			list.Add(item);
		}
	}
}
