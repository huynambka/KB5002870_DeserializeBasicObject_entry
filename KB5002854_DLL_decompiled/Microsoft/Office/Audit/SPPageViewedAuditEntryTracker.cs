using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.Office.Audit;

internal static class SPPageViewedAuditEntryTracker
{
	private static Random randomNum = new Random();

	internal static void SuppressPageViewed()
	{
		try
		{
			SPRequestUsageMonitoredScope local = SPRequestUsageMonitoredScope.Local;
			if (local != null)
			{
				local.SuppressPageViewedAudit();
			}
			else if (randomNum.NextDouble() < 0.1)
			{
				ULS.SendTraceWithCallStackTag(20722956u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPPageViewedAuditEntryTracker.SuppressPageViewed: WARNING! - current request's flag could not be set because SPRequestUsageMonitoredScope object not found");
			}
			else
			{
				ULS.SendTraceTag(20722957u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPPageViewedAuditEntryTracker.SuppressPageViewed: WARNING! - current request's flag could not be set because SPRequestUsageMonitoredScope object not found");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20722958u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "SPPageViewedAuditEntryTracker.SuppressPageViewed: Exception occurred. Details - {0}", ex.ToString());
		}
	}

	internal static bool GetPageViewedSupressionFlag()
	{
		bool result = false;
		try
		{
			SPRequestUsageMonitoredScope local = SPRequestUsageMonitoredScope.Local;
			if (local != null)
			{
				result = local.HasPageViewedAuditSuppressed;
			}
			else if (randomNum.NextDouble() < 0.1)
			{
				ULS.SendTraceWithCallStackTag(20722959u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPPageViewedAuditEntryTracker.GetPageViewedSupressionFlag: WARNING! - current request's flag could not be preserved because SPRequestUsageMonitoredScope object not found");
			}
			else
			{
				ULS.SendTraceTag(20722960u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPPageViewedAuditEntryTracker.GetPageViewedSupressionFlag: WARNING! - current request's flag could not be preserved because SPRequestUsageMonitoredScope object not found");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20722961u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "SPPageViewedAuditEntryTracker.GetPageViewedSupressionFlag: Exception occurred. Details - {0}", ex.ToString());
		}
		return result;
	}
}
