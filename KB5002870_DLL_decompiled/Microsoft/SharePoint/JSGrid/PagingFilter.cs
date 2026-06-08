using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PagingFilter
{
	internal IEnumerable<Range> Ranges { get; private set; }

	internal int FirstVisibleCount { get; private set; }

	public PagingFilter(int firstVisibleCount)
	{
		FirstVisibleCount = firstVisibleCount;
	}

	public PagingFilter(IEnumerable<Range> ranges)
	{
		Ranges = ((ranges != null) ? ranges : new Range[0]);
	}
}
