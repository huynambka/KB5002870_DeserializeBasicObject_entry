using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.FileServices.StsomWrappers;

internal class PagedResult<T>
{
	public T[] Items { get; private set; }

	public string PagingInfo { get; private set; }

	public PagedResult(IEnumerable<T> items, string pagingInfo)
	{
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		Items = items.ToArray();
		PagingInfo = pagingInfo;
	}
}
