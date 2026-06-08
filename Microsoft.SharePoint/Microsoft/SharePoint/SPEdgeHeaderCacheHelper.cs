using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001A5B RID: 6747
	internal class SPEdgeHeaderCacheHelper
	{
		// Token: 0x06010EBA RID: 69306 RVA: 0x0068D889 File Offset: 0x0068BA89
		internal static bool IsTimeExpired(DateTimeOffset expirationTime)
		{
			return DateTimeOffset.Compare(DateTimeOffset.Now, expirationTime) > 0;
		}
	}
}
