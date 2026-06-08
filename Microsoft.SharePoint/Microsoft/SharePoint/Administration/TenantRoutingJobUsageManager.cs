using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C52 RID: 3154
	internal static class TenantRoutingJobUsageManager
	{
		// Token: 0x06008806 RID: 34822 RVA: 0x003C2524 File Offset: 0x003C0724
		internal static void WriteUsageEntry(TenantRoutingJobUsageEntry usageEntry)
		{
			try
			{
				SPUsageManager local = SPUsageManager.Local;
				if (null != local && !local.LogUsage(usageEntry))
				{
					ULS.SendTraceTag(19708115U, ULSCat.msoulscat_WSS_TenantRouting, ULSTraceLevel.High, "Unable to write TenantRoutingJobUsageEntry.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19708116U, ULSCat.msoulscat_WSS_TenantRouting, ULSTraceLevel.High, "An exception occurred while writing TenantRoutingJobUsageEntry.  Exception details: {0}", new object[] { ex.ToString() });
			}
		}
	}
}
