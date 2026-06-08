using System.Collections.Generic;

namespace Microsoft.Vroom.Extensions;

public static class ListExtensions
{
	public static List<T> AddIfNotNull<T>(this List<T> list, T element)
	{
		if (element != null)
		{
			list.Add(element);
		}
		return list;
	}
}
