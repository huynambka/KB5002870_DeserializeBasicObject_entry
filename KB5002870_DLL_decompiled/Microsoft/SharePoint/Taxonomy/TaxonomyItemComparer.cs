using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.Taxonomy;

internal sealed class TaxonomyItemComparer<T> : IComparer<T> where T : TaxonomyItem
{
	internal TaxonomyItemComparer()
	{
	}

	public int Compare(T item1, T item2)
	{
		if (item1 != null && item2 != null)
		{
			return string.Compare(item1.Name, item2.Name, ignoreCase: false, CultureInfo.CurrentUICulture);
		}
		if (item1 == null)
		{
			return -1;
		}
		return 1;
	}
}
