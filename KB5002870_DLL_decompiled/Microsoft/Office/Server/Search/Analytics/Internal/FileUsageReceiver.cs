using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Analytics.SignalStore;
using Microsoft.Office.Server.Search.lib.OM.Analytics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Analytics.Internal;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class FileUsageReceiver : SPUsageReceiver
{
	private const int BatchSize = 10000;

	private const int NumberOfRetries = 2;

	private static readonly ICache<Guid, IContentSignalStoreClient> Cache = (ICache<Guid, IContentSignalStoreClient>)(object)new Cache<Guid, IContentSignalStoreClient>();

	private readonly FileUsageDataToSignalStore fileUsageDataToSignalStore = new FileUsageDataToSignalStore(Cache, SsaProxyWrapperLookup.GetSignalApiForWebApplication, 10000, 2);

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void UsageImported(SPUsageReceiverProperties usageProperties)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		if (!SearchAdminUtils.IsSpo() || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SignalStoreModifiedAuditLogEvents))
		{
			return;
		}
		if (usageProperties == null)
		{
			throw new ArgumentNullException("usageProperties");
		}
		ULS.SendTraceTag(4994581u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "FileUsageReceiver: Importing of SPAnalyticsFileEntries has started.");
		UsageReceiverLogger usageReceiverLogger = new UsageReceiverLogger("FileUsageReceiver");
		DateTime dateTime = DateTime.MaxValue;
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("FileUsageReceiver.UsageImported");
			try
			{
				List<SPFileUsageEntry> list = new List<SPFileUsageEntry>();
				while (usageProperties.UsageEntries.MoveNext())
				{
					SPUsageEntry current = usageProperties.UsageEntries.Current;
					SPFileUsageEntry val2 = (SPFileUsageEntry)(object)((current is SPFileUsageEntry) ? current : null);
					dateTime = ((((SPUsageEntry)val2).TimestampUtc < dateTime) ? ((SPUsageEntry)val2).TimestampUtc : dateTime);
					if (val2 != null)
					{
						list.Add(val2);
					}
				}
				SignalsToSignalStoreResult signalsToSignalStoreResult = fileUsageDataToSignalStore.SendSignalsToSignalStoreThroughSsaProxy(list);
				ModifiedSignalsToSignalStore val3 = new ModifiedSignalsToSignalStore(signalsToSignalStoreResult.NumberOfEntriesFilteredOut, signalsToSignalStoreResult.NumberOfSignalsSuccessful, signalsToSignalStoreResult.NumberOfSignalsFailed);
				SPSimpleUsageEventLog.WriteLog((SPSimpleUsageEvent)(object)val3);
				ULS.SendTraceTag(4994582u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "Sent {0} SPFileUsageEntries to Signal store as {1} signals. {2} signals failed to be sent, {3} entries were filtered out. Number of items in cache is {4}.", list.Count, signalsToSignalStoreResult.NumberOfSignalsSuccessful, signalsToSignalStoreResult.NumberOfSignalsFailed, signalsToSignalStoreResult.NumberOfEntriesFilteredOut, Cache.NumberOfItems);
				usageReceiverLogger.NumberOfEntries = list.Count;
				usageReceiverLogger.NumberOfEntriesFilteredOut = signalsToSignalStoreResult.NumberOfEntriesFilteredOut;
				usageReceiverLogger.NumberOfEntriesToSend = list.Count - signalsToSignalStoreResult.NumberOfEntriesFilteredOut;
				usageReceiverLogger.MaxEventLatencySeconds = ((dateTime != DateTime.MaxValue) ? ((int)(DateTime.UtcNow - dateTime).TotalSeconds) : 0);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4994583u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "FileUsageReceiver: Error importing SPFileUsageEntries.  " + ex);
			usageReceiverLogger.SetExceptionType(ex);
		}
		usageReceiverLogger.Log();
		ULS.SendTraceTag(4994584u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "FileUsageReceiver: Importing of SPFileUsageEntries has stopped. ");
	}
}
