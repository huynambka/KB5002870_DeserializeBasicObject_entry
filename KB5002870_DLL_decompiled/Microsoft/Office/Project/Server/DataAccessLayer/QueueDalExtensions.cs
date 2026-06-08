using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal static class QueueDalExtensions
{
	public static ISet<T> ToSafeSet<T>(this IEnumerable<T> enumerable)
	{
		return enumerable?.ToSet();
	}

	public static ISet<int> ToSafeIntSet<T>(this IEnumerable<T> enumerable) where T : IConvertible
	{
		return enumerable?.Select((T item) => item.ToInt32(null)).ToSet();
	}
}
