using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.ApplicationPages.TenantAdministration;

internal class DisplayParameterComparer : IComparer<DisplayParameter>
{
	public int Compare(DisplayParameter x, DisplayParameter y)
	{
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x.IsIdentifier && !y.IsIdentifier)
		{
			return 1;
		}
		if (!x.IsIdentifier && y.IsIdentifier)
		{
			return -1;
		}
		return string.Compare(x.ParameterDisplayName, y.ParameterDisplayName, StringComparison.Ordinal);
	}
}
