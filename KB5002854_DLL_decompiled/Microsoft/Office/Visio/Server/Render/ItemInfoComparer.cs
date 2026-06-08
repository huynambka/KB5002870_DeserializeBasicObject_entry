using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Visio.Server.Render;

internal sealed class ItemInfoComparer : IComparer<IItemInfo>
{
	private readonly CultureInfo culture;

	private readonly bool emptyKeyFirst;

	public ItemInfoComparer(CultureInfo culture, bool emptyKeyFirst)
	{
		this.culture = culture;
		this.emptyKeyFirst = emptyKeyFirst;
	}

	public int Compare(IItemInfo x, IItemInfo y)
	{
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		checked
		{
			if (string.IsNullOrEmpty(x.SortKey))
			{
				if (string.IsNullOrEmpty(y.SortKey))
				{
					return x.Index - y.Index;
				}
				if (!emptyKeyFirst)
				{
					return 1;
				}
				return -1;
			}
			if (string.IsNullOrEmpty(y.SortKey))
			{
				if (!emptyKeyFirst)
				{
					return -1;
				}
				return 1;
			}
			int num = string.Compare(x.SortKey, y.SortKey, ignoreCase: true, culture);
			if (num == 0)
			{
				return x.Index - y.Index;
			}
			return num;
		}
	}
}
