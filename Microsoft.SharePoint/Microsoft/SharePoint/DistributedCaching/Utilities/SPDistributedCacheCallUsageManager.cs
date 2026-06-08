using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A58 RID: 6744
	public static class SPDistributedCacheCallUsageManager
	{
		// Token: 0x06010E97 RID: 69271 RVA: 0x0068D3DC File Offset: 0x0068B5DC
		internal static void WriteUsageEntry(SPDistributedCacheUsageEntry usageEntry)
		{
			try
			{
				SPUsageManager local = SPUsageManager.Local;
				if (null != local && !local.LogUsage(usageEntry))
				{
					ULS.SendTraceTag(2396704U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to write SPDistributedCache call usage entry.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2396705U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An exception occurred while writing a SPDistributedCache call usage entry.  Exception details: {0}", new object[] { ex.ToString() });
			}
		}
	}
}
