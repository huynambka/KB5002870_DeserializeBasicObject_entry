using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Analytics.Internal;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AnalyticsCustomRequestUsageReceiver : SPUsageReceiver
{
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void UsageImported(SPUsageReceiverProperties usageProperties)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		if (usageProperties == null)
		{
			throw new ArgumentNullException("usageProperties");
		}
		ULS.SendTraceTag(930465u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AnalyticsCustomRequestUsageReceiver: Importing of SPAnalyticsUsageEntries has started.");
		UsageReceiverLogger usageReceiverLogger = new UsageReceiverLogger("AnalyticsCustomRequestUsageReceiver");
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("AnalyticsCustomRequestUsageReceiver.UsageImported");
			try
			{
				AnalyticsUsageDataImporter analyticsUsageDataImporter = new AnalyticsUsageDataImporter();
				analyticsUsageDataImporter.ImportRequestUsageEntries(usageProperties.UsageEntries, AnalyticsUsageType.SPAnalyticsUsageEntry, usageReceiverLogger);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(930466u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "AnalyticsCustomRequestUsageReceiver: Error importing SPAnalyticsUsageEntries.  " + ex);
			usageReceiverLogger.SetExceptionType(ex);
		}
		usageReceiverLogger.Log();
		ULS.SendTraceTag(930467u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AnalyticsCustomRequestUsageReceiver: Importing of SPAnalyticsUsageEntries has stopped. ");
	}
}
