using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal static class SPServiceCallUsageManager
{
	internal static void WriteUsageEntry(SPServiceCallUsageEntry usageEntry)
	{
		try
		{
			SPUsageManager local = SPUsageManager.Local;
			if (null != local && !local.LogUsage(usageEntry))
			{
				ULS.SendTraceTag(2160213u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to write service call usage entry.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2160214u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An exception occurred while writing a service call usage entry.  Exception details: {0}", ex.ToString());
		}
	}
}
