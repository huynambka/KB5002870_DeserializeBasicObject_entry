using System;

namespace Microsoft.SharePoint;

internal class SPEdgeHeaderCacheHelper
{
	internal static bool IsTimeExpired(DateTimeOffset expirationTime)
	{
		return DateTimeOffset.Compare(DateTimeOffset.Now, expirationTime) > 0;
	}
}
