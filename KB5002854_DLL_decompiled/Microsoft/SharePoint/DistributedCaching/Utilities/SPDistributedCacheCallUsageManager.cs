using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

public static class SPDistributedCacheCallUsageManager
{
	internal static void WriteUsageEntry(SPDistributedCacheUsageEntry usageEntry)
	{
		try
		{
			SPUsageManager local = SPUsageManager.Local;
			if (null != local && !local.LogUsage(usageEntry))
			{
				ULS.SendTraceTag(2396704u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to write SPDistributedCache call usage entry.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2396705u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An exception occurred while writing a SPDistributedCache call usage entry.  Exception details: {0}", ex.ToString());
		}
	}
}
