using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Microsoft.Practices.ObjectBuilder2;

public static class EnumerableExtensions
{
	public static void ForEach<TItem>(this IEnumerable<TItem> sequence, Action<TItem> action)
	{
		foreach (TItem item in sequence)
		{
			action(item);
		}
	}

	public static string JoinStrings<TItem>(this IEnumerable<TItem> sequence, string separator, Func<TItem, string> converter)
	{
		StringBuilder stringBuilder = new StringBuilder();
		sequence.Aggregate(stringBuilder, delegate(StringBuilder builder, TItem item)
		{
			if (builder.Length > 0)
			{
				builder.Append(separator);
			}
			builder.Append(converter(item));
			return builder;
		});
		return stringBuilder.ToString();
	}

	public static string JoinStrings<TItem>(this IEnumerable<TItem> sequence, string separator)
	{
		return sequence.JoinStrings(separator, (TItem item) => item.ToString());
	}
}
