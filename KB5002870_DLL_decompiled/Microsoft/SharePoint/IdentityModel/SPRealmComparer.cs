using System;

namespace Microsoft.SharePoint.IdentityModel;

internal static class SPRealmComparer
{
	public static bool Compare(string realm1, string realm2)
	{
		return string.Equals(realm1, realm2, StringComparison.OrdinalIgnoreCase);
	}
}
