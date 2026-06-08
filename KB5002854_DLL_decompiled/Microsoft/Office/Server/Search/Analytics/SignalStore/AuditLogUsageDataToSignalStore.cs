using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.lib.OM.Analytics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal sealed class AuditLogUsageDataToSignalStore
{
	private sealed class AuditLogEntry
	{
		public SharePointAuditOperation Operation { get; private set; }

		public string User { get; private set; }

		public Guid SiteSubscriptionId { get; private set; }

		public string SiteId { get; private set; }

		public string WebId { get; private set; }

		public string ListId { get; private set; }

		public string UniqueId { get; private set; }

		public DateTime TimeStamp { get; private set; }

		public string Url { get; private set; }

		public string FileExtension { get; private set; }

		public Guid CorrelationId { get; private set; }

		public string UserAgent { get; private set; }

		public string ActionType { get; private set; }

		public string Workload { get; private set; }

		public string OrganizationId { get; private set; }

		public string AADUserId { get; private set; }

		public string GroupId { get; private set; }

		public string SendToS2O { get; private set; }

		public AuditLogEntry(SharePointAuditOperation operation, string user, Guid siteSubscriptionId, string siteId, string webId, string listId, string uniqueId, DateTime timeStamp, string url, string fileExtension, Guid correlationId, string userAgent, string workload, string organizationId, string aadUserId = null, string groupId = null, string sendToS2O = null)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			Operation = operation;
			User = user ?? string.Empty;
			SiteSubscriptionId = siteSubscriptionId;
			SiteId = siteId;
			WebId = webId;
			ListId = listId;
			UniqueId = uniqueId;
			TimeStamp = timeStamp;
			Url = url ?? string.Empty;
			FileExtension = fileExtension ?? string.Empty;
			CorrelationId = correlationId;
			UserAgent = userAgent ?? string.Empty;
			ActionType = GetActionType(operation);
			Workload = workload;
			OrganizationId = organizationId;
			AADUserId = aadUserId;
			GroupId = groupId;
			SendToS2O = sendToS2O;
		}

		private string GetActionType(SharePointAuditOperation operation)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Invalid comparison between Unknown and I4
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and I4
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Invalid comparison between Unknown and I4
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between Unknown and I4
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Invalid comparison between Unknown and I4
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Invalid comparison between Unknown and I4
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Invalid comparison between Unknown and I4
			if ((int)operation == 35 || (int)operation == 39)
			{
				return "Modified";
			}
			if ((int)operation == 107 || (int)operation == 33 || (int)operation == 134 || (int)operation == 168)
			{
				return "Viewed";
			}
			if ((int)operation == 74)
			{
				return "SiteCollectionCreated";
			}
			return string.Empty;
		}
	}

	private sealed class SignalsStatistics
	{
		private readonly Dictionary<string, List<AuditLogEntry>> entries = new Dictionary<string, List<AuditLogEntry>>(3);

		private readonly Dictionary<string, int> skipped = new Dictionary<string, int>();

		public void AddEntry(string actionType, AuditLogEntry entry)
		{
			if (!entries.TryGetValue(actionType, out var value))
			{
				value = new List<AuditLogEntry>();
				entries.Add(actionType, value);
			}
			value.Add(entry);
		}

		public void SkipEntry(string reason)
		{
			if (skipped.TryGetValue(reason, out var value))
			{
				skipped[reason] = value + 1;
			}
			else
			{
				skipped.Add(reason, 1);
			}
		}

		public string GetSummary()
		{
			StringBuilder stringBuilder = new StringBuilder(500);
			foreach (KeyValuePair<string, List<AuditLogEntry>> entry in entries)
			{
				stringBuilder.AppendFormat("[{0}:{1};Actions:({2});FileTypes({3})]", entry.Key, entry.Value.Count, string.Join(",", from x in entry.Value
					group x by x.Operation into x
					select $"{x.Key}:{x.Count()}"), string.Join(",", from x in entry.Value
					group x by x.FileExtension into x
					select $"{x.Key}:{x.Count()}"));
			}
			stringBuilder.AppendFormat("[Skipped:{0}]", string.Join(",", skipped.Select((KeyValuePair<string, int> x) => $"{x.Key}:{x.Value}")));
			return stringBuilder.ToString();
		}
	}

	private const string Source = "SPUnifiedAuditEntry";

	public const string ModifiedActionType = "Modified";

	public const string ViewedActionType = "Viewed";

	public const string SiteCollectionCreatedActionType = "SiteCollectionCreated";

	private const int ExpireMonths = 3;

	private static readonly Guid SiteCollectionCreatedKillSwitch = new Guid("0fad8f91-8872-4139-b350-9295d51cd771");

	private static readonly Guid UserFromSerializedDataKillSwitch = new Guid("ee9c94d7-0337-41d3-ac45-7e899aa02601");

	private readonly Func<IContentSignalStoreClient> signalStoreClientFactory;

	private readonly int batchSize;

	private readonly int numberOfRetries;

	private readonly ISiteSubscriptionMap siteSubscriptionMap;

	private IContentSignalStoreClient signalStoreClient;

	public AuditLogUsageDataToSignalStore(Func<IContentSignalStoreClient> signalStoreClientFactory, ISiteSubscriptionMap siteSubscriptionMap, int batchSize, int numberOfRetries)
	{
		this.signalStoreClientFactory = signalStoreClientFactory;
		signalStoreClient = signalStoreClientFactory();
		this.batchSize = batchSize;
		this.numberOfRetries = numberOfRetries;
		this.siteSubscriptionMap = siteSubscriptionMap;
	}

	public SignalsToSignalStoreResult SendSignalsToSignalStore(IEnumerable<SPLogEventUsageEntry> entries, SignalsFilter filter)
	{
		SignalsToSignalStoreResult signalsToSignalStoreResult = new SignalsToSignalStoreResult();
		IList<AuditLogEntry> list = ConvertToAuditLogEntries(entries);
		IList<AnalyticsSignal> list2 = ConvertToSignals(list, filter);
		signalsToSignalStoreResult.NumberOfEntriesFilteredOut = list.Count - list2.Count;
		IEnumerable<IList<AnalyticsSignal>> batches = UsageDataUtils.GetBatches(list2, batchSize);
		foreach (IList<AnalyticsSignal> item in batches)
		{
			bool flag = false;
			for (int i = 0; i < numberOfRetries; i++)
			{
				try
				{
					signalStoreClient.SendAnalyticsSignals(item);
					flag = true;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20722334u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "AuditLogUsageDataToSignalStore: Failed to send {0} signals to Signal Store through SSA Proxy (retry: {1}): {2}", item.Count, i, ex);
					signalStoreClient = signalStoreClientFactory();
					continue;
				}
				break;
			}
			if (flag)
			{
				signalsToSignalStoreResult.NumberOfSignalsSuccessful += item.Count;
			}
			else
			{
				signalsToSignalStoreResult.NumberOfSignalsFailed += item.Count;
			}
		}
		return signalsToSignalStoreResult;
	}

	private bool ShouldCreateSignal(AuditLogEntry entry, SignalsFilter filter, SignalsStatistics statistics)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Invalid comparison between Unknown and I4
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Invalid comparison between Unknown and I4
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Invalid comparison between Unknown and I4
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Invalid comparison between Unknown and I4
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Invalid comparison between Unknown and I4
		if (string.IsNullOrEmpty(entry.User))
		{
			statistics.SkipEntry("MissingUser");
			return false;
		}
		if (entry.SiteSubscriptionId == Guid.Empty)
		{
			statistics.SkipEntry("MissingSSID");
			return false;
		}
		if (string.IsNullOrEmpty(entry.Url))
		{
			statistics.SkipEntry("MissingURL");
			return false;
		}
		if (string.IsNullOrEmpty(entry.ActionType))
		{
			statistics.SkipEntry("UnsupportedAction");
			return false;
		}
		if (!SPKillSwitch.IsActivated(SiteCollectionCreatedKillSwitch, "08/01/2017", "GPSCOD_SiteCollectionCreated") && (int)entry.Operation == 74)
		{
			statistics.AddEntry("SiteCollectionCreated", entry);
			return true;
		}
		if (filter.SkipMissingUserAgent && string.IsNullOrEmpty(entry.UserAgent))
		{
			statistics.SkipEntry("MissingUserAgent");
			return false;
		}
		if ((int)entry.Operation != 134 && (int)entry.Operation != 168)
		{
			if (!UsageDataUtils.IsEligibleDocument(entry.Url))
			{
				statistics.SkipEntry("Unsupported");
				return false;
			}
			if (!filter.SendOneNote && string.Equals(entry.FileExtension, "one", StringComparison.InvariantCultureIgnoreCase))
			{
				statistics.SkipEntry("BlockedOneNote");
				return false;
			}
		}
		if (!string.IsNullOrEmpty(entry.UserAgent) && filter.ExcludedUserAgents != null && filter.ExcludedUserAgents.TryGetValue(entry.ActionType, out var value) && value.Any(entry.UserAgent.StartsWith))
		{
			statistics.SkipEntry("BlockedUserAgent");
			return false;
		}
		if (filter.SendViewed && entry.ActionType == "Viewed")
		{
			if ((int)entry.Operation == 134)
			{
				if (filter.SendPageViewed)
				{
					statistics.AddEntry(entry.ActionType, entry);
					return true;
				}
				statistics.SkipEntry("UnsupportedPageViewed");
				return false;
			}
			if ((int)entry.Operation == 168)
			{
				if (filter.SendClientViewSignaled)
				{
					statistics.AddEntry(entry.ActionType, entry);
					return true;
				}
				statistics.SkipEntry("UnsupportedClientViewSignaled");
				return false;
			}
			statistics.AddEntry(entry.ActionType, entry);
			return true;
		}
		if (filter.SendModified && entry.ActionType == "Modified")
		{
			statistics.AddEntry(entry.ActionType, entry);
			return true;
		}
		statistics.SkipEntry("Other");
		return false;
	}

	private IList<AnalyticsSignal> ConvertToSignals(IList<AuditLogEntry> entries, SignalsFilter filter)
	{
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Invalid comparison between Unknown and I4
		List<AnalyticsSignal> list = new List<AnalyticsSignal>(entries.Count);
		SignalsStatistics signalsStatistics = new SignalsStatistics();
		foreach (AuditLogEntry entry in entries)
		{
			try
			{
				if (ShouldCreateSignal(entry, filter, signalsStatistics))
				{
					AnalyticsSignal analyticsSignal = new AnalyticsSignal();
					analyticsSignal.Actor = new AnalyticsActor
					{
						Id = entry.User,
						TenantId = entry.SiteSubscriptionId
					};
					analyticsSignal.Action = new AnalyticsAction
					{
						UserTime = entry.TimeStamp,
						ExpireTime = entry.TimeStamp.AddMonths(3),
						Properties = new Dictionary<string, string>(2)
					};
					analyticsSignal.Item = new AnalyticsItem
					{
						Id = entry.Url,
						Properties = new Dictionary<string, string>(4)
					};
					analyticsSignal.Source = "SPUnifiedAuditEntry";
					AnalyticsSignal analyticsSignal2 = analyticsSignal;
					analyticsSignal2.Action.ActionType = entry.ActionType;
					analyticsSignal2.Action.Properties.Add("Operation", ((object)entry.Operation).ToString());
					analyticsSignal2.Action.Properties.Add("UserAgent", entry.UserAgent);
					analyticsSignal2.Item.Properties.Add("CorrelationId", entry.CorrelationId.ToString("D"));
					analyticsSignal2.Item.Properties.Add("SiteId", entry.SiteId);
					analyticsSignal2.Item.Properties.Add("SendToS2O", entry.SendToS2O);
					if ((int)entry.Operation == 74)
					{
						analyticsSignal2.Item.Properties.Add("Workload", entry.Workload);
						analyticsSignal2.Item.Properties.Add("OrganizationId", entry.OrganizationId);
						analyticsSignal2.Item.Properties.Add("GroupId", entry.GroupId);
						analyticsSignal2.Item.Properties.Add("AADUserId", entry.AADUserId);
					}
					else
					{
						analyticsSignal2.Item.Properties.Add("ListId", entry.ListId);
						analyticsSignal2.Item.Properties.Add("WebId", entry.WebId);
						analyticsSignal2.Item.Properties.Add("UniqueId", entry.UniqueId);
					}
					list.Add(analyticsSignal2);
				}
			}
			catch (Exception ex)
			{
				signalsStatistics.SkipEntry("Exception");
				ULS.SendTraceTag(22647073u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Monitorable, "AuditLogUsageDataToSignalStore: Failed to convert entry {0} to signal with exception: {1}", entry.CorrelationId, ex);
			}
		}
		ULS.SendTraceTag(20722336u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AuditLogUsageDataToSignalStore: Converted {0} audit log entries to signals: {1}", list.Count, signalsStatistics.GetSummary());
		return list;
	}

	private IList<AuditLogEntry> ConvertToAuditLogEntries(IEnumerable<SPLogEventUsageEntry> entries)
	{
		List<AuditLogEntry> list = new List<AuditLogEntry>();
		int num = 0;
		foreach (SPLogEventUsageEntry entry in entries)
		{
			AuditLogEntry auditLogEntry = ParseAuditLogEntry(entry);
			if (auditLogEntry == null)
			{
				num++;
			}
			else
			{
				list.Add(auditLogEntry);
			}
		}
		ULS.SendTraceTag(20722337u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AuditLogUsageDataToSignalStore: Parsed {0} audit log entries, failed {1}.", list.Count, num);
		return list;
	}

	private AuditLogEntry ParseAuditLogEntry(SPLogEventUsageEntry entry)
	{
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Invalid comparison between Unknown and I4
		try
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			Dictionary<string, object> data = javaScriptSerializer.Deserialize<Dictionary<string, object>>((string)entry.CustomProperties["SerializedData"]);
			string stringValue = GetStringValue(data, "Operation");
			if (string.IsNullOrEmpty(stringValue))
			{
				throw new InvalidOperationException("'Operation' field not present.");
			}
			if (!Enum.TryParse<SharePointAuditOperation>(stringValue, out SharePointAuditOperation result))
			{
				throw new InvalidOperationException($"'{stringValue}' is not valid SharePointAuditOperation.");
			}
			string user = (SPKillSwitch.IsActivated(UserFromSerializedDataKillSwitch, "15/03/2018", "GPSCOD_UserFromSerializedData") ? ((SPUsageEntry)entry).User : GetStringValue(data, "<UserId>"));
			string stringValue2 = GetStringValue(data, "Site");
			string stringValue3 = GetStringValue(data, "WebId");
			string stringValue4 = GetStringValue(data, "ListId");
			string stringValue5 = GetStringValue(data, "ListItemUniqueId");
			string stringValue6 = GetStringValue(data, "<ObjectId>");
			string stringValue7 = GetStringValue(data, "SourceFileExtension");
			string stringValue8 = GetStringValue(data, "UserAgent");
			string stringValue9 = GetStringValue(data, "Workload");
			string stringValue10 = GetStringValue(data, "OrganizationId");
			Guid siteSubscriptionId = ((SPUsageEntry)entry).SiteSubscriptionId;
			if (siteSubscriptionId == Guid.Empty && !string.IsNullOrEmpty(stringValue10) && Guid.TryParse(stringValue10, out var result2))
			{
				siteSubscriptionMap.TryGetSiteSubscription(result2, out siteSubscriptionId);
			}
			string aadUserId = null;
			string groupId = null;
			string sendToS2O = null;
			Dictionary<string, object> dictionary = null;
			if (entry.CustomProperties.TryGetValue("EventProperties", out var value))
			{
				dictionary = javaScriptSerializer.Deserialize<Dictionary<string, object>>((string)value);
				if ((int)result == 74)
				{
					aadUserId = GetStringValue(dictionary, "AADUserId");
					groupId = GetStringValue(dictionary, "GroupId");
				}
				sendToS2O = GetStringValue(dictionary, "S2O");
			}
			return new AuditLogEntry(result, user, siteSubscriptionId, stringValue2, stringValue3, stringValue4, stringValue5, DateTime.SpecifyKind(((SPUsageEntry)entry).TimestampUtc, DateTimeKind.Utc), stringValue6, stringValue7, ((SPUsageEntry)entry).CorrelationId, stringValue8, stringValue9, stringValue10, aadUserId, groupId, sendToS2O);
		}
		catch (ThreadAbortException)
		{
			throw;
		}
		catch (ThreadInterruptedException)
		{
			throw;
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(20722338u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "AuditLogUsageDataToSignalStore: Failed to parse audit log entry with correlation id {0}: {1}", ((SPUsageEntry)entry).CorrelationId, ex4);
			return null;
		}
	}

	private string GetStringValue(IDictionary<string, object> data, string key)
	{
		if (data.TryGetValue(key, out var value) && value is string result)
		{
			return result;
		}
		return string.Empty;
	}
}
