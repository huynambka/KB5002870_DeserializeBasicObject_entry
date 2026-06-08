using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities;

internal class SPCaseInsensitiveEqualityComparer : IEqualityComparer<string>
{
	public bool Equals(string x, string y)
	{
		if (x == null && y == null)
		{
			return true;
		}
		return 0 == string.Compare(x, y, StringComparison.OrdinalIgnoreCase);
	}

	public int GetHashCode(string x)
	{
		return x.ToUpperInvariant().GetHashCode();
	}
}
