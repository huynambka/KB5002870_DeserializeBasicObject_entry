using System;

namespace Microsoft.SharePoint.Administration.Claims;

internal static class SPTrustedNameIdComparer
{
	public static bool Matches(string nameIdA, string nameIdB)
	{
		return nameIdA.Equals(nameIdB, StringComparison.Ordinal);
	}
}
