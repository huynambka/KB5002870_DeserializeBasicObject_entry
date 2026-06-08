using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities;

internal class SPPrincipalInfoEqualityComparer : IEqualityComparer<SPPrincipalInfo>
{
	private static SPPrincipalInfoEqualityComparer s_EqualityComparer = new SPPrincipalInfoEqualityComparer();

	internal static IEqualityComparer<SPPrincipalInfo> EqualityComparer => s_EqualityComparer;

	public bool Equals(SPPrincipalInfo x, SPPrincipalInfo y)
	{
		if (x == null || y == null)
		{
			return false;
		}
		if (x.PrincipalType == y.PrincipalType)
		{
			return 0 == string.Compare(x.LoginName, y.LoginName, StringComparison.InvariantCultureIgnoreCase);
		}
		return false;
	}

	public int GetHashCode(SPPrincipalInfo obj)
	{
		return obj.LoginName.ToLowerInvariant().GetHashCode();
	}
}
