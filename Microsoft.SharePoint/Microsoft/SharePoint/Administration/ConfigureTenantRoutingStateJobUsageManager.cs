using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B97 RID: 2967
	internal static class ConfigureTenantRoutingStateJobUsageManager
	{
		// Token: 0x06007E01 RID: 32257 RVA: 0x00397E88 File Offset: 0x00396088
		internal static void WriteUsageEntry(ConfigureTenantRoutingStateJobEntry usageEntry)
		{
			try
			{
				SPUsageManager local = SPUsageManager.Local;
				if (null != local && !local.LogUsage(usageEntry))
				{
					ULS.SendTraceTag(20472984U, ULSCat.msoulscat_WSS_TenantRouting, ULSTraceLevel.High, "Unable to write ConfigureTenantRoutingStateJobEntry.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20472985U, ULSCat.msoulscat_WSS_TenantRouting, ULSTraceLevel.High, "An exception occurred while writing ConfigureTenantRoutingStateJobEntry.  Exception details: {0}", new object[] { ex.ToString() });
			}
		}
	}
}
