using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Events;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class CrawlDocumentStatsTraceAggregator : CrawlerTraceAggregator<CrawlDocumentStatsDataBuffer>
{
	private string tableName = "Search_CrawlDocumentStats";

	private Dictionary<string, long[]> correlationIdTimeMap;

	private List<SPColumnDefinition> columnCache = new List<SPColumnDefinition>();

	private Dictionary<Guid, Dictionary<int, Dictionary<string, Guid>>> bufferMap;

	private Dictionary<FreshnessConstants, int> FreshnessBucketMap;

	private int[] FreshnessBucketLimits;

	private IList<SPColumnDefinition> columns
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0315: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0341: Unknown result type (might be due to invalid IL or missing references)
			//IL_0357: Unknown result type (might be due to invalid IL or missing references)
			//IL_036d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0383: Unknown result type (might be due to invalid IL or missing references)
			//IL_0399: Unknown result type (might be due to invalid IL or missing references)
			//IL_03af: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03db: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0407: Unknown result type (might be due to invalid IL or missing references)
			//IL_041d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0433: Unknown result type (might be due to invalid IL or missing references)
			//IL_0449: Unknown result type (might be due to invalid IL or missing references)
			//IL_045f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0475: Unknown result type (might be due to invalid IL or missing references)
			//IL_048b: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
			if (columnCache.Count == 0)
			{
				columnCache.Add(new SPColumnDefinition("ApplicationId", SqlDbType.UniqueIdentifier));
				columnCache.Add(new SPColumnDefinition("CrawlComponentId", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("CrawlId", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ContentSourceId", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("NumDocuments", SqlDbType.BigInt));
				columnCache.Add(new SPColumnDefinition("IsHighPriority", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("RepositoryTime", SqlDbType.BigInt));
				columnCache.Add(new SPColumnDefinition("ProtocolHandlerTime", SqlDbType.BigInt));
				columnCache.Add(new SPColumnDefinition("Filtering", SqlDbType.BigInt));
				columnCache.Add(new SPColumnDefinition("CTSTime", SqlDbType.BigInt));
				columnCache.Add(new SPColumnDefinition("SQLTime", SqlDbType.BigInt));
				columnCache.Add(new SPColumnDefinition("GathererTime", SqlDbType.BigInt));
				columnCache.Add(new SPColumnDefinition("TimeSpentInLinksTable", SqlDbType.BigInt));
				columnCache.Add(new SPColumnDefinition("TimeSpentInQueue", SqlDbType.BigInt));
				columnCache.Add(new SPColumnDefinition("ActionAddModify", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ActionDelete", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ActionSecurityOnly", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ActionNoIndex", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ActionNotModified", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ActionSingleThreadedFD", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ActionError", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ActionRetry", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ActionOther", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("LessThan15Min", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("LessThan30Min", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("LessThan1Hour", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("LessThan4Hours", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("LessThan1Day", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("LessThan1Week", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("LessThan1Month", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("GreaterThan1Month", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ApplicationName", SqlDbType.NVarChar, 1024));
				columnCache.Add(new SPColumnDefinition("ContentSourceName", SqlDbType.NVarChar, 1024));
				columnCache.Add(new SPColumnDefinition("ThreadWaitingTime", SqlDbType.BigInt));
				columnCache.Add(new SPColumnDefinition("NumGetRequests", SqlDbType.BigInt));
				columnCache.Add(new SPColumnDefinition("NumPostRequests", SqlDbType.BigInt));
				columnCache.Add(new SPColumnDefinition("DiscoveryTime", SqlDbType.BigInt));
				columnCache.Add(new SPColumnDefinition("CTSTimeFromContentPipeline", SqlDbType.BigInt));
				columnCache.Add(new SPColumnDefinition("IndexerTimeFromContentPipeline", SqlDbType.BigInt));
				columnCache.Add(new SPColumnDefinition("SPOTime", SqlDbType.BigInt));
				columnCache.Add(new SPColumnDefinition("HybridParserTime", SqlDbType.BigInt));
				columnCache.Add(new SPColumnDefinition("LessThan2Min", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("LessThan5Min", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("LessThan10Min", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("LessThan20Min", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("LessThan45Min", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("LessThan2Hours", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("LessThan8Hours", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("LessThan12Hours", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("LessThan2Days", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("LessThan3Days", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("TimeWaitingForRobotThread", SqlDbType.BigInt));
				columnCache.Add(new SPColumnDefinition("TimeInCompletedQueue", SqlDbType.BigInt));
			}
			return columnCache;
		}
	}

	public CrawlDocumentStatsTraceAggregator()
	{
		bufferMap = new Dictionary<Guid, Dictionary<int, Dictionary<string, Guid>>>();
		FreshnessBucketLimits = new int[17]
		{
			2, 5, 10, 20, 30, 45, 60, 120, 240, 480,
			720, 1440, 2880, 4320, 10080, 43200, 2147483647
		};
		FreshnessBucketMap = new Dictionary<FreshnessConstants, int>();
		FreshnessBucketMap[FreshnessConstants.LessThan2Min] = 0;
		FreshnessBucketMap[FreshnessConstants.LessThan5Min] = 1;
		FreshnessBucketMap[FreshnessConstants.LessThan10Min] = 2;
		FreshnessBucketMap[FreshnessConstants.LessThan20Min] = 3;
		FreshnessBucketMap[FreshnessConstants.LessThan30Min] = 4;
		FreshnessBucketMap[FreshnessConstants.LessThan45Min] = 5;
		FreshnessBucketMap[FreshnessConstants.LessThan1Hour] = 6;
		FreshnessBucketMap[FreshnessConstants.LessThan2Hours] = 7;
		FreshnessBucketMap[FreshnessConstants.LessThan4Hours] = 8;
		FreshnessBucketMap[FreshnessConstants.LessThan8Hours] = 9;
		FreshnessBucketMap[FreshnessConstants.LessThan12Hours] = 10;
		FreshnessBucketMap[FreshnessConstants.LessThan1Day] = 11;
		FreshnessBucketMap[FreshnessConstants.LessThan2Days] = 12;
		FreshnessBucketMap[FreshnessConstants.LessThan3Days] = 13;
		FreshnessBucketMap[FreshnessConstants.LessThan1Week] = 14;
		FreshnessBucketMap[FreshnessConstants.LessThan1Month] = 15;
		FreshnessBucketMap[FreshnessConstants.GreaterThan1Month] = 16;
	}

	public override void ProvisionSchema(ILoggingProvider persist)
	{
		persist.CreateTable(tableName, columns);
	}

	public override void Flush(ILoggingProvider persist)
	{
		CrawlDocumentStatsDataBuffer crawlDocumentStatsDataBuffer = null;
		try
		{
			while ((crawlDocumentStatsDataBuffer = PopNextReadyBuffer()) != null)
			{
				if (crawlDocumentStatsDataBuffer.DiscoveryTimesCount > 0 && crawlDocumentStatsDataBuffer.DiscoveryTimesCount < crawlDocumentStatsDataBuffer.NumDocuments)
				{
					long num = crawlDocumentStatsDataBuffer.NumDocuments - crawlDocumentStatsDataBuffer.DiscoveryTimesCount;
					crawlDocumentStatsDataBuffer.DiscoveryTime += (long)((double)num * ((double)crawlDocumentStatsDataBuffer.DiscoveryTime / (double)crawlDocumentStatsDataBuffer.DiscoveryTimesCount));
					crawlDocumentStatsDataBuffer.DiscoveryTimesCount = crawlDocumentStatsDataBuffer.NumDocuments;
				}
				DateTime eventTime = crawlDocumentStatsDataBuffer.EventTime;
				eventTime = new DateTime(eventTime.Year, eventTime.Month, eventTime.Day, eventTime.Hour, eventTime.Minute, 0, DateTimeKind.Utc);
				persist.WriteDataRowToServer(tableName, columns, eventTime, Environment.MachineName, new object[53]
				{
					crawlDocumentStatsDataBuffer.ApplicationId,
					crawlDocumentStatsDataBuffer.CrawlComponentId,
					crawlDocumentStatsDataBuffer.CrawlId,
					crawlDocumentStatsDataBuffer.ContentSourceId,
					crawlDocumentStatsDataBuffer.NumDocuments,
					crawlDocumentStatsDataBuffer.IsHighPriority,
					crawlDocumentStatsDataBuffer.RepositoryTime,
					crawlDocumentStatsDataBuffer.ProtocolHandlerTime,
					crawlDocumentStatsDataBuffer.Filtering,
					crawlDocumentStatsDataBuffer.CTSTime,
					crawlDocumentStatsDataBuffer.SQLTime,
					crawlDocumentStatsDataBuffer.GathererTime,
					crawlDocumentStatsDataBuffer.TimeSpentInLinksTable,
					crawlDocumentStatsDataBuffer.TimeSpentInQueue,
					crawlDocumentStatsDataBuffer.ActionAddModify,
					crawlDocumentStatsDataBuffer.ActionDelete,
					crawlDocumentStatsDataBuffer.ActionSecurityOnly,
					crawlDocumentStatsDataBuffer.ActionNoIndex,
					crawlDocumentStatsDataBuffer.ActionNotModified,
					crawlDocumentStatsDataBuffer.ActionSingleThreadedFD,
					crawlDocumentStatsDataBuffer.ActionError,
					crawlDocumentStatsDataBuffer.ActionRetry,
					crawlDocumentStatsDataBuffer.ActionAnchor,
					0,
					crawlDocumentStatsDataBuffer.FreshnessBucketValues[FreshnessBucketMap[FreshnessConstants.LessThan30Min]],
					crawlDocumentStatsDataBuffer.FreshnessBucketValues[FreshnessBucketMap[FreshnessConstants.LessThan1Hour]],
					crawlDocumentStatsDataBuffer.FreshnessBucketValues[FreshnessBucketMap[FreshnessConstants.LessThan4Hours]],
					crawlDocumentStatsDataBuffer.FreshnessBucketValues[FreshnessBucketMap[FreshnessConstants.LessThan1Day]],
					crawlDocumentStatsDataBuffer.FreshnessBucketValues[FreshnessBucketMap[FreshnessConstants.LessThan1Week]],
					crawlDocumentStatsDataBuffer.FreshnessBucketValues[FreshnessBucketMap[FreshnessConstants.LessThan1Month]],
					crawlDocumentStatsDataBuffer.FreshnessBucketValues[FreshnessBucketMap[FreshnessConstants.GreaterThan1Month]],
					crawlDocumentStatsDataBuffer.ApplicationName,
					crawlDocumentStatsDataBuffer.ContentSourceName,
					crawlDocumentStatsDataBuffer.ThreadWaitingTime,
					crawlDocumentStatsDataBuffer.NumGetRequests,
					crawlDocumentStatsDataBuffer.NumPostRequests,
					crawlDocumentStatsDataBuffer.DiscoveryTime,
					crawlDocumentStatsDataBuffer.CTSTimeFromContentPipeline,
					crawlDocumentStatsDataBuffer.IndexerTimeFromContentPipeline,
					crawlDocumentStatsDataBuffer.SPOTime,
					crawlDocumentStatsDataBuffer.HybridParserTime,
					crawlDocumentStatsDataBuffer.FreshnessBucketValues[FreshnessBucketMap[FreshnessConstants.LessThan2Min]],
					crawlDocumentStatsDataBuffer.FreshnessBucketValues[FreshnessBucketMap[FreshnessConstants.LessThan5Min]],
					crawlDocumentStatsDataBuffer.FreshnessBucketValues[FreshnessBucketMap[FreshnessConstants.LessThan10Min]],
					crawlDocumentStatsDataBuffer.FreshnessBucketValues[FreshnessBucketMap[FreshnessConstants.LessThan20Min]],
					crawlDocumentStatsDataBuffer.FreshnessBucketValues[FreshnessBucketMap[FreshnessConstants.LessThan45Min]],
					crawlDocumentStatsDataBuffer.FreshnessBucketValues[FreshnessBucketMap[FreshnessConstants.LessThan2Hours]],
					crawlDocumentStatsDataBuffer.FreshnessBucketValues[FreshnessBucketMap[FreshnessConstants.LessThan8Hours]],
					crawlDocumentStatsDataBuffer.FreshnessBucketValues[FreshnessBucketMap[FreshnessConstants.LessThan12Hours]],
					crawlDocumentStatsDataBuffer.FreshnessBucketValues[FreshnessBucketMap[FreshnessConstants.LessThan2Days]],
					crawlDocumentStatsDataBuffer.FreshnessBucketValues[FreshnessBucketMap[FreshnessConstants.LessThan3Days]],
					crawlDocumentStatsDataBuffer.TimeWaitingForRobotThread,
					crawlDocumentStatsDataBuffer.TimeInCompletedQueue
				});
			}
		}
		catch (Exception ex)
		{
			if (crawlDocumentStatsDataBuffer != null)
			{
				PushBackReadyBuffer(crawlDocumentStatsDataBuffer);
			}
			ULS.SendTraceTag(1684829492u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to flush crawl trace monitoring data. {0}", new object[1] { ex.ToString() }));
			throw;
		}
	}

	protected override void AttachParserEventHandlers(MicrosoftSharePointProductsSharePointServerSearchTraceEventParser parser)
	{
		parser.CrawledDocumentStats += onCrawledDocumentStats;
		parser.CrawlMonitoring += onCrawlMonitoring;
	}

	private void onCrawlMonitoring(CrawlMonitoringTraceEvent e)
	{
		if (correlationIdTimeMap == null)
		{
			correlationIdTimeMap = new Dictionary<string, long[]>();
		}
		try
		{
			string correlationId = e.CorrelationId;
			if (correlationIdTimeMap.TryGetValue(correlationId, out var value))
			{
				switch (e.Identity1)
				{
				case 2:
					value[1] += e.TimeSpent1;
					break;
				case 6:
					value[5] += e.TimeSpent1;
					break;
				case 8:
					value[7] += e.TimeSpent1;
					break;
				case 9:
					value[8] += e.TimeSpent1;
					break;
				}
				switch (e.Identity2)
				{
				case 1:
					value[0] += e.TimeSpent2;
					break;
				case 7:
					value[6] += e.TimeSpent2;
					break;
				}
				value[2] += e.TimeSpent3;
				value[3] += e.Buffer1;
				value[4] += e.Buffer2;
				return;
			}
			if (e.Identity1 == 2)
			{
				correlationIdTimeMap[correlationId] = new long[9] { e.TimeSpent2, e.TimeSpent1, e.TimeSpent3, e.Buffer1, e.Buffer2, 0L, 0L, 0L, 0L };
			}
			else if (e.Identity1 == 6)
			{
				correlationIdTimeMap[correlationId] = new long[9] { 0L, 0L, 0L, 0L, 0L, e.TimeSpent1, e.TimeSpent2, 0L, 0L };
			}
			else if (e.Identity1 == 8)
			{
				correlationIdTimeMap[correlationId] = new long[9] { 0L, 0L, 0L, 0L, 0L, 0L, 0L, e.TimeSpent1, 0L };
			}
			else if (e.Identity1 == 9)
			{
				correlationIdTimeMap[correlationId] = new long[9] { 0L, 0L, 0L, 0L, 0L, 0L, 0L, 0L, e.TimeSpent1 };
			}
			if (correlationIdTimeMap.Count > 10000000)
			{
				ULS.SendTraceTag(7947588u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Too many correlationIDs in progress: {0}, emptying the correlationIdTimeMap", new object[1] { correlationIdTimeMap.Count }));
				correlationIdTimeMap = new Dictionary<string, long[]>();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926485u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Error in onCrawlMonitoring event {0}", new object[1] { ex.ToString() }));
			throw;
		}
	}

	private void addTransactionDataToBuffer(CrawlDocumentStatsDataBuffer curBuffer, CrawledDocumentStatsTraceEvent e, Guid applicationId, int isHighPriority)
	{
		curBuffer.ApplicationId = applicationId;
		curBuffer.CrawlComponentId = e.CrawlComponentId;
		curBuffer.CrawlId = e.CrawlId;
		curBuffer.ContentSourceId = e.ContentSourceId;
		curBuffer.NumDocuments++;
		curBuffer.SQLTime += e.SQLTime;
		curBuffer.CTSTime += e.CTSTime;
		curBuffer.GathererTime += e.GathererTime;
		curBuffer.IsHighPriority = isHighPriority;
		curBuffer.TimeSpentInLinksTable += e.TimeInLinksTable;
		curBuffer.TimeSpentInQueue += e.TimeInQueue;
		if (e.TimeFromModifiedToDiscovery >= 0)
		{
			curBuffer.DiscoveryTime += e.TimeFromModifiedToDiscovery;
			curBuffer.DiscoveryTimesCount++;
		}
		long num = -1L;
		if (e.TimeFromModifiedToCommit >= 0)
		{
			num = e.TimeFromModifiedToCommit;
			if (e.TimeFromModifiedToDiscovery >= 0)
			{
				num += e.TimeFromModifiedToDiscovery;
			}
			else if (curBuffer.DiscoveryTimesCount > 0)
			{
				num += curBuffer.DiscoveryTime / curBuffer.DiscoveryTimesCount;
			}
			num /= 60;
		}
		curBuffer.TimeWaitingForRobotThread += e.TimeWaitingForRobotThread;
		curBuffer.TimeInCompletedQueue += e.TimeInCompletedQueue;
		string correlationId = e.CorrelationId;
		if (correlationIdTimeMap != null && correlationIdTimeMap.TryGetValue(correlationId, out var value))
		{
			curBuffer.RepositoryTime += value[0];
			curBuffer.ProtocolHandlerTime += value[1];
			curBuffer.ThreadWaitingTime += value[2];
			curBuffer.NumGetRequests += value[3];
			curBuffer.NumPostRequests += value[4];
			curBuffer.CTSTimeFromContentPipeline += value[5];
			curBuffer.IndexerTimeFromContentPipeline += value[6];
			curBuffer.SPOTime += value[7];
			curBuffer.HybridParserTime += value[8];
			correlationIdTimeMap.Remove(correlationId);
		}
		int num2 = e.ActionType;
		if ((num2 & 0x4000) == 16384)
		{
			curBuffer.ActionRetry++;
		}
		else if ((num2 & 0x2000) == 8192)
		{
			curBuffer.ActionError++;
		}
		if ((num2 & 0x1000) == 4096)
		{
			curBuffer.ActionSingleThreadedFD++;
			num2 &= -4097;
		}
		switch (num2)
		{
		case 0:
			curBuffer.ActionAddModify++;
			break;
		case 1:
			curBuffer.ActionDelete++;
			break;
		case 2:
			curBuffer.ActionSecurityOnly++;
			break;
		case 4:
			curBuffer.ActionNotModified++;
			break;
		case 3:
			curBuffer.ActionNoIndex++;
			break;
		case 5:
			curBuffer.ActionAnchor++;
			break;
		}
		curBuffer.ApplicationName = GetAppGuidToNameMap(e.ApplicationId);
		curBuffer.ContentSourceName = GetContentSourceNameFromID(e.ApplicationId, e.ContentSourceId);
		if ((num2 & 0x2000) == 8192 || num2 == 2 || num < 0)
		{
			return;
		}
		for (int i = 0; i < 17; i++)
		{
			if (num < FreshnessBucketLimits[i])
			{
				curBuffer.FreshnessBucketValues[i]++;
				break;
			}
		}
	}

	private void onCrawledDocumentStats(CrawledDocumentStatsTraceEvent e)
	{
		AccessActiveBuffers(delegate(Dictionary<Guid, CrawlDocumentStatsDataBuffer> activeBuffers)
		{
			try
			{
				Dictionary<int, Dictionary<string, Guid>> value = null;
				Dictionary<string, Guid> value2 = null;
				Guid searchApplicationIdFromName = GetSearchApplicationIdFromName(e.ApplicationId);
				if (searchApplicationIdFromName == Guid.Empty)
				{
					ULS.SendTraceTag(1684829493u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "onCrawlerPing(): Failed to retrieve search service application id. Application name: {0}", new object[1] { e.ApplicationId }));
				}
				_ = Guid.Empty;
				_ = Guid.Empty;
				if (!bufferMap.TryGetValue(searchApplicationIdFromName, out value))
				{
					value = new Dictionary<int, Dictionary<string, Guid>>();
					bufferMap[searchApplicationIdFromName] = value;
				}
				if (!value.TryGetValue(e.CrawlId, out value2))
				{
					value2 = new Dictionary<string, Guid>();
					value[e.CrawlId] = value2;
				}
				CrawlDocumentStatsDataBuffer value3 = null;
				Guid value4 = Guid.Empty;
				string empty = string.Empty;
				empty = ((e.IsHighPriorityTransaction != 0) ? "Continuous" : "Regular");
				if (!value2.TryGetValue(empty + e.CrawlComponentId, out value4))
				{
					value4 = Guid.NewGuid();
					value2[empty + e.CrawlComponentId] = value4;
				}
				if (!activeBuffers.TryGetValue(value4, out value3))
				{
					value3 = (activeBuffers[value4] = new CrawlDocumentStatsDataBuffer());
				}
				addTransactionDataToBuffer(value3, e, searchApplicationIdFromName, e.IsHighPriorityTransaction);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1684829494u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "onCrawledDocumentStats(): Failed to read crawl trace monitoring data. {0}", new object[1] { ex.ToString() }));
			}
		});
	}
}
