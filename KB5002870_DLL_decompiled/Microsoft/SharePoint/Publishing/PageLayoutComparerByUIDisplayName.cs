using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Publishing;

internal class PageLayoutComparerByUIDisplayName : IComparer<PageLayout>
{
	public int Compare(PageLayout x, PageLayout y)
	{
		return string.Compare(x.UIDisplayName, y.UIDisplayName, StringComparison.CurrentCultureIgnoreCase);
	}
}
