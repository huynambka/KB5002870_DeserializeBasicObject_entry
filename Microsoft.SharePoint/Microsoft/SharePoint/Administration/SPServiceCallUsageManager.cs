using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B6D RID: 2925
	internal static class SPServiceCallUsageManager
	{
		// Token: 0x06007C9E RID: 31902 RVA: 0x00392C90 File Offset: 0x00390E90
		internal static void WriteUsageEntry(SPServiceCallUsageEntry usageEntry)
		{
			try
			{
				SPUsageManager local = SPUsageManager.Local;
				if (null != local && !local.LogUsage(usageEntry))
				{
					ULS.SendTraceTag(2160213U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to write service call usage entry.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2160214U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An exception occurred while writing a service call usage entry.  Exception details: {0}", new object[] { ex.ToString() });
			}
		}
	}
}
