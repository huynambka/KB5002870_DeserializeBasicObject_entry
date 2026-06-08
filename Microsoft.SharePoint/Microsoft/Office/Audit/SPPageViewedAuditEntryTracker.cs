using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.Office.Audit
{
	// Token: 0x020002A2 RID: 674
	internal static class SPPageViewedAuditEntryTracker
	{
		// Token: 0x06002178 RID: 8568 RVA: 0x001DA940 File Offset: 0x001D8B40
		internal static void SuppressPageViewed()
		{
			try
			{
				SPRequestUsageMonitoredScope local = SPRequestUsageMonitoredScope.Local;
				if (local != null)
				{
					local.SuppressPageViewedAudit();
				}
				else if (SPPageViewedAuditEntryTracker.randomNum.NextDouble() < 0.1)
				{
					ULS.SendTraceWithCallStackTag(20722956U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPPageViewedAuditEntryTracker.SuppressPageViewed: WARNING! - current request's flag could not be set because SPRequestUsageMonitoredScope object not found");
				}
				else
				{
					ULS.SendTraceTag(20722957U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPPageViewedAuditEntryTracker.SuppressPageViewed: WARNING! - current request's flag could not be set because SPRequestUsageMonitoredScope object not found");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20722958U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "SPPageViewedAuditEntryTracker.SuppressPageViewed: Exception occurred. Details - {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06002179 RID: 8569 RVA: 0x001DA9E0 File Offset: 0x001D8BE0
		internal static bool GetPageViewedSupressionFlag()
		{
			bool flag = false;
			try
			{
				SPRequestUsageMonitoredScope local = SPRequestUsageMonitoredScope.Local;
				if (local != null)
				{
					flag = local.HasPageViewedAuditSuppressed;
				}
				else if (SPPageViewedAuditEntryTracker.randomNum.NextDouble() < 0.1)
				{
					ULS.SendTraceWithCallStackTag(20722959U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPPageViewedAuditEntryTracker.GetPageViewedSupressionFlag: WARNING! - current request's flag could not be preserved because SPRequestUsageMonitoredScope object not found");
				}
				else
				{
					ULS.SendTraceTag(20722960U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPPageViewedAuditEntryTracker.GetPageViewedSupressionFlag: WARNING! - current request's flag could not be preserved because SPRequestUsageMonitoredScope object not found");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20722961U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "SPPageViewedAuditEntryTracker.GetPageViewedSupressionFlag: Exception occurred. Details - {0}", new object[] { ex.ToString() });
			}
			return flag;
		}

		// Token: 0x040016C0 RID: 5824
		private static Random randomNum = new Random();
	}
}
