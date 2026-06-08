using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C55 RID: 3157
	internal static class VerifyTenantConfiguredRoutingStateJobUsageManager
	{
		// Token: 0x0600882C RID: 34860 RVA: 0x003C2A84 File Offset: 0x003C0C84
		internal static void WriteUsageEntry(VerifyTenantConfiguredRoutingStateJobEntry usageEntry)
		{
			try
			{
				SPUsageManager local = SPUsageManager.Local;
				if (null != local && !local.LogUsage(usageEntry))
				{
					ULS.SendTraceTag(20472986U, ULSCat.msoulscat_WSS_TenantRouting, ULSTraceLevel.High, "Unable to write VerifyTenantConfiguredRoutingStateJobEntry.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20472987U, ULSCat.msoulscat_WSS_TenantRouting, ULSTraceLevel.High, "An exception occurred while writing VerifyTenantConfiguredRoutingStateJobEntry.  Exception details: {0}", new object[] { ex.ToString() });
			}
		}
	}
}
