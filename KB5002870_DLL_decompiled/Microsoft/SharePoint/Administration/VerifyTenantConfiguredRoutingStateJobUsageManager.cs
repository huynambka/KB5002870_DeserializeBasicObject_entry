using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal static class VerifyTenantConfiguredRoutingStateJobUsageManager
{
	internal static void WriteUsageEntry(VerifyTenantConfiguredRoutingStateJobEntry usageEntry)
	{
		try
		{
			SPUsageManager local = SPUsageManager.Local;
			if (null != local && !local.LogUsage(usageEntry))
			{
				ULS.SendTraceTag(20472986u, ULSCat.msoulscat_WSS_TenantRouting, ULSTraceLevel.High, "Unable to write VerifyTenantConfiguredRoutingStateJobEntry.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20472987u, ULSCat.msoulscat_WSS_TenantRouting, ULSTraceLevel.High, "An exception occurred while writing VerifyTenantConfiguredRoutingStateJobEntry.  Exception details: {0}", ex.ToString());
		}
	}
}
