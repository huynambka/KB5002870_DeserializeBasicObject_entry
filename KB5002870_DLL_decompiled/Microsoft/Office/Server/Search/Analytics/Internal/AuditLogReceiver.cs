using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Analytics.SignalStore;
using Microsoft.Office.Server.Search.lib.OM.Analytics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Analytics.Internal;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AuditLogReceiver : SPUsageReceiver
{
	private const int BatchSize = 10000;

	private const int NumberOfRetries = 2;

	private readonly AuditLogUsageDataToSignalStore auditLogUsageDataToSignalStore = new AuditLogUsageDataToSignalStore(() => (IContentSignalStoreClient)new ContentSignalStoreClient(), new SiteSubscriptionMap(), 10000, 2);

	private static readonly Guid BlockNoisyUserAgentsKillSwitch = new Guid("1d50c8c4-a5b5-4d98-abc9-c50a6500bd30");

	public override void UsageImported(SPUsageReceiverProperties usageProperties)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (!SearchAdminUtils.IsSpo())
		{
			return;
		}
		ULS.SendTraceTag(20722330u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AuditLogReceiver: Import of audit log entries has started.");
		UsageReceiverLogger usageReceiverLogger = new UsageReceiverLogger("AuditLogReceiver");
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("AuditLogReceiver.UsageImported");
			try
			{
				List<SPLogEventUsageEntry> list = new List<SPLogEventUsageEntry>(10000);
				while (usageProperties.UsageEntries.MoveNext())
				{
					SPUsageEntry current = usageProperties.UsageEntries.Current;
					SPLogEventUsageEntry val2 = (SPLogEventUsageEntry)(object)((current is SPLogEventUsageEntry) ? current : null);
					if (val2 != null)
					{
						list.Add(val2);
					}
				}
				Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>(2);
				if (!SPKillSwitch.IsActivated(BlockNoisyUserAgentsKillSwitch, "05/08/2017", "GPSCOD_BlockNoisyUserAgents"))
				{
					dictionary.Add("Modified", new List<string> { "Office Shredding Service" });
					dictionary.Add("Viewed", new List<string> { "Office Shredding Service", "Microsoft SkyDriveSync" });
					if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SignalStoreViewedWacAuditLogEvents))
					{
						dictionary["Viewed"].Add("MSWAC");
					}
				}
				SignalsFilter signalsFilter = new SignalsFilter();
				signalsFilter.SendModified = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SignalStoreModifiedAuditLogEvents);
				signalsFilter.SendViewed = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SignalStoreViewedAuditLogEvents);
				signalsFilter.SendOneNote = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SignalStoreOneNoteAuditLogEvents);
				signalsFilter.SendPageViewed = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SignalStorePageViewedAuditLogEvents);
				signalsFilter.SendClientViewSignaled = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WexSitePagesActivityAPI);
				signalsFilter.SkipMissingUserAgent = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SignalStoreBlockMissingUserAgentEvents);
				signalsFilter.ExcludedUserAgents = dictionary;
				SignalsFilter filter = signalsFilter;
				SignalsToSignalStoreResult signalsToSignalStoreResult = auditLogUsageDataToSignalStore.SendSignalsToSignalStore(list, filter);
				ULS.SendTraceTag(20722331u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AuditLogReceiver: Sent {0} audit log entries to signal store as {1} signals. {2} signals failed to be sent, {3} entries were filtered out.", list.Count, signalsToSignalStoreResult.NumberOfSignalsSuccessful, signalsToSignalStoreResult.NumberOfSignalsFailed, signalsToSignalStoreResult.NumberOfEntriesFilteredOut);
				usageReceiverLogger.MaxEventLatencySeconds = ((list.Count > 0) ? ((int)(DateTime.UtcNow - list.Min((SPLogEventUsageEntry x) => ((SPUsageEntry)x).TimestampUtc)).TotalSeconds) : 0);
				usageReceiverLogger.NumberOfEntries = list.Count;
				usageReceiverLogger.NumberOfEntriesToSend = signalsToSignalStoreResult.NumberOfSignalsSuccessful + signalsToSignalStoreResult.NumberOfSignalsFailed;
				usageReceiverLogger.NumberOfEntriesFilteredOut = list.Count - usageReceiverLogger.NumberOfEntriesToSend;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20722332u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "AuditLogReceiver: Error importing SPLogEventUsageEntries: " + ex);
			usageReceiverLogger.SetExceptionType(ex);
		}
		usageReceiverLogger.Log();
		ULS.SendTraceTag(20722333u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AuditLogReceiver: Import of audit log entries has stopped.");
	}
}
