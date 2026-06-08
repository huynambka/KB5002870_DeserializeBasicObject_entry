using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.lib.OM.Analytics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal class FileUsageDataToSignalStore
{
	private const string ActionType = "Modified";

	private const string Source = "EventStore";

	private const string PutFromCobalt = "PUT_From_Cobalt";

	private const string PutFromNonCobalt = "PUT_From_NonCobalt";

	private const int ExpireMonths = 3;

	private readonly int batchSize = 10000;

	private readonly int numberOfRetries = 3;

	private readonly ICache<Guid, IContentSignalStoreClient> cache;

	private readonly Func<Guid, IContentSignalStoreClient> addValueOnCacheMissFunction;

	public FileUsageDataToSignalStore(ICache<Guid, IContentSignalStoreClient> cache, Func<Guid, IContentSignalStoreClient> addValueOnCacheMissFunction, int batchSize, int numberOfRetries)
	{
		this.cache = cache;
		this.addValueOnCacheMissFunction = addValueOnCacheMissFunction;
		this.batchSize = batchSize;
		this.numberOfRetries = numberOfRetries;
	}

	internal SignalsToSignalStoreResult SendSignalsToSignalStoreThroughSsaProxy(IEnumerable<SPFileUsageEntry> entries)
	{
		SignalsToSignalStoreResult signalsToSignalStoreResult = new SignalsToSignalStoreResult();
		IEnumerable<SPFileUsageEntry> usableEntries = GetUsableEntries(entries);
		signalsToSignalStoreResult.NumberOfEntriesFilteredOut = entries.Count() - usableEntries.Count();
		foreach (IGrouping<Guid, SPFileUsageEntry> item in from entry in usableEntries
			group entry by entry.WebApplicationId)
		{
			try
			{
				signalsToSignalStoreResult += SendSignalsToSignalStoreForWebApplication(item, item.First().WebApplicationId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4994587u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "SendSignalsToSignalStoreThroughSsaProxy: error sending fileUsage entries to SSA Proxy for webApplicationId {0}: {1} ", item.First().WebApplicationId, ex);
			}
		}
		return signalsToSignalStoreResult;
	}

	internal IEnumerable<SPFileUsageEntry> GetUsableEntries(IEnumerable<SPFileUsageEntry> entries)
	{
		List<SPFileUsageEntry> list = new List<SPFileUsageEntry>();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		foreach (SPFileUsageEntry entry in entries)
		{
			num++;
			if (entry.WebApplicationId == Guid.Empty)
			{
				num2++;
				continue;
			}
			if (string.IsNullOrEmpty(((SPUsageEntry)entry).User))
			{
				num3++;
				continue;
			}
			if (!UsageDataUtils.IsEligibleDocument(entry.ServerRelativeUrl))
			{
				num4++;
				continue;
			}
			if (IsFalseEntry(entry))
			{
				num5++;
				continue;
			}
			list.Add(entry);
			num6++;
		}
		ULS.SendTraceTag(5571937u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "FileUsageDataToSignalStore: filtered out {0} entries with empty webApplicationId, {1} entries with empty user, {2} entries for non-elegible documents and {3} false entries. {4}/{5} entries were usable.", num2, num3, num4, num5, num6, num);
		return list;
	}

	private SignalsToSignalStoreResult SendSignalsToSignalStoreForWebApplication(IEnumerable<SPFileUsageEntry> entries, Guid webApplicationId)
	{
		SignalsToSignalStoreResult signalsToSignalStoreResult = new SignalsToSignalStoreResult();
		IList<AnalyticsSignal> analyticsSignalsFromFileUsageEntries = GetAnalyticsSignalsFromFileUsageEntries(entries);
		IEnumerable<IList<AnalyticsSignal>> batches = UsageDataUtils.GetBatches(analyticsSignalsFromFileUsageEntries, batchSize);
		foreach (IList<AnalyticsSignal> item in batches)
		{
			if (SendAnalyticsSignalToSsaProxy(item, webApplicationId))
			{
				signalsToSignalStoreResult.NumberOfSignalsSuccessful += item.Count();
			}
			else
			{
				signalsToSignalStoreResult.NumberOfSignalsFailed += item.Count();
			}
		}
		return signalsToSignalStoreResult;
	}

	private bool SendAnalyticsSignalToSsaProxy(IList<AnalyticsSignal> signals, Guid webApplicationId)
	{
		bool flag = false;
		for (int i = 0; i <= numberOfRetries; i++)
		{
			IContentSignalStoreClient val = cache.Lookup(webApplicationId, addValueOnCacheMissFunction, flag, (TimeSpan?)null);
			try
			{
				val.SendAnalyticsSignals(signals);
				return true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4994588u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "Failed to send {0} modified signals to Signal Store through SSA Proxy for webApplicationId {1} (retry {2}): {3}", signals.Count, webApplicationId, i, ex);
				flag = true;
			}
		}
		return false;
	}

	internal static IList<AnalyticsSignal> GetAnalyticsSignalsFromFileUsageEntries(IEnumerable<SPFileUsageEntry> entries)
	{
		IList<AnalyticsSignal> list = new List<AnalyticsSignal>();
		foreach (IGrouping<List<object>, SPFileUsageEntry> item in from entry in entries
			group entry by new List<object>
			{
				((SPUsageEntry)entry).User,
				((SPUsageEntry)entry).SiteSubscriptionId,
				entry.SiteUrl,
				entry.ServerRelativeUrl
			})
		{
			DateTime value = item.Max((SPFileUsageEntry entry) => ((SPUsageEntry)entry).TimestampUtc);
			value = DateTime.SpecifyKind(value, DateTimeKind.Utc);
			SPFileUsageEntry val = item.First();
			AnalyticsSignal analyticsSignal = new AnalyticsSignal();
			analyticsSignal.Actor = new AnalyticsActor();
			analyticsSignal.Actor.Id = ((SPUsageEntry)val).User;
			analyticsSignal.Actor.TenantId = ((SPUsageEntry)val).SiteSubscriptionId;
			analyticsSignal.Action = new AnalyticsAction();
			analyticsSignal.Action.ActionType = "Modified";
			analyticsSignal.Action.UserTime = value;
			analyticsSignal.Action.ExpireTime = value.AddMonths(3);
			analyticsSignal.Item = new AnalyticsItem();
			analyticsSignal.Item.Id = string.Format(CultureInfo.CurrentCulture, "{0}/{1}", new object[2]
			{
				val.SiteUrl.TrimEnd('/'),
				val.ServerRelativeUrl.TrimStart('/')
			});
			analyticsSignal.Source = "EventStore";
			list.Add(analyticsSignal);
		}
		return list;
	}

	internal static bool IsFalseEntry(SPFileUsageEntry entry)
	{
		if (!(entry.OperationType == "PUT_From_Cobalt") || entry.BlobStoreMetrics.Queries > 0)
		{
			if (entry.OperationType == "PUT_From_NonCobalt")
			{
				return entry.GenericFdaMetrics.TotalUnitsOfChangeCount <= 0;
			}
			return false;
		}
		return true;
	}
}
