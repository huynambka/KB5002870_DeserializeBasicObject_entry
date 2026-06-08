using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Access.Services;

internal static class EnumerableExtensions
{
	public static T Merge<T>(this IEnumerable<T> obj, T emptyValue, Func<T, T, T> mergeExpression)
	{
		return obj.DefaultIfEmpty(emptyValue).Aggregate((T left, T right) => mergeExpression(left, right));
	}

	public static string SeparateBy(this IEnumerable<string> items, string separator)
	{
		return items.Merge(string.Empty, (string left, string right) => left + separator + right);
	}

	public static SqlString SeparateBy(this IEnumerable<SqlString> items, string separator)
	{
		IEnumerable<SqlString> obj = items.Where((SqlString sqlString) => !SqlString.IsNullOrEmpty(sqlString));
		SqlString sqlSeparator = SqlString.Constant(separator);
		return obj.Merge(SqlString.Empty, (SqlString left, SqlString right) => left + sqlSeparator + right);
	}

	public static IEnumerable<T> OrderedDistinct<T>(this IEnumerable<T> items, IEqualityComparer<T> comparer)
	{
		HashSet<T> hash = new HashSet<T>(comparer);
		foreach (T item in items)
		{
			if (hash.Add(item))
			{
				yield return item;
			}
		}
	}

	public static IEnumerable<T> OrderedDistinct<T>(this IEnumerable<T> items)
	{
		return items.OrderedDistinct(EqualityComparer<T>.Default);
	}
}
