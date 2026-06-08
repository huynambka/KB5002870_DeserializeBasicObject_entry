using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal static class TenantRoutingJobUsageManager
{
	internal static void WriteUsageEntry(TenantRoutingJobUsageEntry usageEntry)
	{
		try
		{
			SPUsageManager local = SPUsageManager.Local;
			if (null != local && !local.LogUsage(usageEntry))
			{
				ULS.SendTraceTag(19708115u, ULSCat.msoulscat_WSS_TenantRouting, ULSTraceLevel.High, "Unable to write TenantRoutingJobUsageEntry.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19708116u, ULSCat.msoulscat_WSS_TenantRouting, ULSTraceLevel.High, "An exception occurred while writing TenantRoutingJobUsageEntry.  Exception details: {0}", ex.ToString());
		}
	}
}
