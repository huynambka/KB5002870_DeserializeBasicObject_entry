using System.Collections.Generic;

namespace Microsoft.SharePoint.Publishing;

internal class SummaryLinkOrderComparer : IComparer<SummaryLink>
{
	public int Compare(SummaryLink linkA, SummaryLink linkB)
	{
		int num = 0;
		if (linkA.Order > linkB.Order)
		{
			return 1;
		}
		if (linkA.Order < linkB.Order)
		{
			return -1;
		}
		return 0;
	}
}
