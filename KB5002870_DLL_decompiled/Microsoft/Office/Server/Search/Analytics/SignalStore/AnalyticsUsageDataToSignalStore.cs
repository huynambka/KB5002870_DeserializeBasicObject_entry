using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.lib.OM.Analytics;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal class AnalyticsUsageDataToSignalStore
{
	internal const string ActionType = "Viewed";

	internal const string Source = "EventStore";

	internal const int ExpireNumberOfMonths = 3;

	internal const int AcceptableNumberOfHoursInFuture = 1;

	internal static void SendSignalsToSignalStore(IEnumerable<AnalyticsUsageEvent> mEntriesList, SearchServiceApplication analyticsServiceApplication, int batchSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SearchSignalStoreClient val = new SearchSignalStoreClient((IAnalyticsServiceApplication)(object)analyticsServiceApplication);
		foreach (IList<AnalyticsUsageEvent> batch in UsageDataUtils.GetBatches(GetFilteredAnalyticsUsageEventForSignalStore(mEntriesList), batchSize))
		{
			try
			{
				val.SendAnalyticsSignals(GetAnalyticsSignalsFromEventStoreEntries(batch));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4785483u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "Failed to send {0} signals from usage events to the SSA. {1}", batch.Count(), ex);
			}
		}
	}

	internal static IEnumerable<AnalyticsUsageEvent> GetFilteredAnalyticsUsageEventForSignalStore(IEnumerable<AnalyticsUsageEvent> mEntriesList)
	{
		return from usageEvent in mEntriesList
			where usageEvent.EventTypeId == 1
			where DocumentTypeAcceptable(usageEvent)
			where EventTimeAcceptable(usageEvent, DateTime.UtcNow)
			where !usageEvent.CustomData.Contains("userId_mismatch")
			where !usageEvent.UserIdRaw.StartsWith("anon:")
			select usageEvent;
	}

	internal static IList<AnalyticsSignal> GetAnalyticsSignalsFromEventStoreEntries(IEnumerable<AnalyticsUsageEvent> mEntriesList)
	{
		IList<AnalyticsSignal> list = new List<AnalyticsSignal>();
		foreach (AnalyticsUsageEvent mEntries in mEntriesList)
		{
			AnalyticsSignal analyticsSignal = new AnalyticsSignal();
			analyticsSignal.Actor = new AnalyticsActor();
			analyticsSignal.Actor.Id = mEntries.UserIdRaw;
			analyticsSignal.Actor.TenantId = mEntries.TenantId;
			analyticsSignal.Action = new AnalyticsAction();
			analyticsSignal.Action.ActionType = "Viewed";
			analyticsSignal.Action.UserTime = mEntries.TimeStamp;
			analyticsSignal.Action.ExpireTime = mEntries.TimeStamp.AddMonths(3);
			analyticsSignal.Action.Properties = new Dictionary<string, string>
			{
				{
					"Weight",
					mEntries.Weight.ToString(CultureInfo.InvariantCulture)
				},
				{
					"ScopeId",
					mEntries.ScopeId.ToString()
				},
				{ "SessionId", mEntries.SessionId },
				{
					"WebApplicationId",
					mEntries.WebApplicationId.ToString()
				},
				{
					"SiteId",
					mEntries.SiteId.ToString()
				}
			};
			analyticsSignal.Item = new AnalyticsItem();
			analyticsSignal.Item.Id = mEntries.ItemId;
			analyticsSignal.Source = "EventStore";
			list.Add(analyticsSignal);
		}
		return list;
	}

	internal static bool EventTimeAcceptable(AnalyticsUsageEvent usageEvent, DateTime currentDateTime)
	{
		if ((usageEvent.TimeStamp - currentDateTime).TotalHours > 1.0)
		{
			ULS.SendTraceTag(4785484u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "SendSignalsToSignalStore: The data won't be logged. The timestamp {0} refers to a time in the future.", usageEvent.TimeStamp);
			return false;
		}
		if ((currentDateTime - usageEvent.TimeStamp).TotalDays > (double)AnalyticsEventStoreConfiguration.EntryValidDayWindow)
		{
			ULS.SendTraceTag(4785485u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "SendSignalsToSignalStore: The data won't be logged. The timestamp {0} is too old.", usageEvent.TimeStamp);
			return false;
		}
		return true;
	}

	internal static bool DocumentTypeAcceptable(AnalyticsUsageEvent usageEvent)
	{
		if (UsageDataUtils.IsEligibleDocument(usageEvent.ItemId, out var extension))
		{
			return true;
		}
		ULS.SendTraceTag(5252695u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "SendSignalsToSignalStore: The data won't be logged. The document type {0} is not valid.", extension);
		return false;
	}
}
