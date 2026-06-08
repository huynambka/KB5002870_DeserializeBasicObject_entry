using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal static class ConfigureTenantRoutingStateJobUsageManager
{
	internal static void WriteUsageEntry(ConfigureTenantRoutingStateJobEntry usageEntry)
	{
		try
		{
			SPUsageManager local = SPUsageManager.Local;
			if (null != local && !local.LogUsage(usageEntry))
			{
				ULS.SendTraceTag(20472984u, ULSCat.msoulscat_WSS_TenantRouting, ULSTraceLevel.High, "Unable to write ConfigureTenantRoutingStateJobEntry.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20472985u, ULSCat.msoulscat_WSS_TenantRouting, ULSTraceLevel.High, "An exception occurred while writing ConfigureTenantRoutingStateJobEntry.  Exception details: {0}", ex.ToString());
		}
	}
}
