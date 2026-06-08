using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Events;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class CrawlerHitTraceAggregator : CrawlerTraceAggregator<CrawlerHitDataBuffer>
{
	private enum SharepointObjectType
	{
		VirtualServer = 1,
		ContentDB,
		SiteCollection,
		Site,
		List,
		Folder,
		ListItem,
		ListItemAttachment
	}

	private enum RequestType
	{
		GetRequest = 101
	}

	private enum CacheHitType
	{
		VirtualServerLocalCacheHit = 201,
		VirtualServerLocalCacheMiss,
		SiteCollectionLocalCacheHit,
		SiteCollectionLocalCacheMiss,
		SiteCollectionGlobalCacheHit,
		SiteCollectionGlobalCacheMiss,
		SiteLocalCacheHit,
		SiteLocalCacheMiss,
		SiteGlobalCacheHit,
		SiteGlobalCacheMiss,
		ListLocalCacheHit,
		ListLocalCacheMiss,
		ListGlobalCacheHit,
		ListGlobalCacheMiss
	}

	private string tableName = "Search_WSSCrawlStats";

	private List<SPColumnDefinition> columnCache = new List<SPColumnDefinition>();

	private CrawlerHitDataBuffer crawlHitBuffer;

	private IList<SPColumnDefinition> columns
	{
		get
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_031e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0334: Unknown result type (might be due to invalid IL or missing references)
			//IL_034a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0360: Unknown result type (might be due to invalid IL or missing references)
			//IL_0376: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0410: Unknown result type (might be due to invalid IL or missing references)
			//IL_0426: Unknown result type (might be due to invalid IL or missing references)
			//IL_043c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0452: Unknown result type (might be due to invalid IL or missing references)
			if (columnCache.Count == 0)
			{
				columnCache.Add(new SPColumnDefinition("ContentDBHitCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ContentDBTimeSpent", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("VirtualServerHitCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("VirtualServerTimeSpent", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("VirtualServerLocalCacheHitCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("VirtualServerLocalCacheMissCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("SiteCollectionHitCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("SiteCollectionTimeSpent", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("SiteCollectionLocalCacheHitCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("SiteCollectionLocalCacheMissCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("SiteCollectionGlobalCacheHitCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("SiteCollectionGlobalCacheMissCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("SiteHitCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("SiteTimeSpent", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("SiteLocalCacheHitCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("SiteLocalCacheMissCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("SiteGlobalCacheHitCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("SiteGlobalCacheMissCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ListHitCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ListTimeSpent", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ListLocalCacheHitCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ListLocalCacheMissCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ListGlobalCacheHitCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ListGlobalCacheMissCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("FolderHitCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("FolderTimeSpent", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ListItemHitCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ListItemTimeSpent", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ListItemAttachmentsHitCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ListItemAttachmentsTimeSpent", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("GetRequestsCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("GetRequestsTimeSpent", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("VirtualServerIISLatency", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("VirtualServerSPRequestDuration", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ContentDBIISLatency", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ContentDBSPRequestDuration", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("SiteCollectionIISLatency", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("SiteCollectionSPRequestDuration", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("SiteIISLatency", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("SiteSPRequestDuration", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ListIISLatency", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ListSPRequestDuration", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("FolderIISLatency", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("FolderSPRequestDuration", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ListItemIISLatency", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ListItemSPRequestDuration", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ListItemAttachmentIISLatency", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ListItemAttachmentSPRequestDuration", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("GetRequestIISLatency", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("GetRequestSPRequestDuration", SqlDbType.Int));
			}
			return columnCache;
		}
	}

	public CrawlerHitTraceAggregator()
	{
		crawlHitBuffer = new CrawlerHitDataBuffer();
		crawlHitBuffer.Reset();
	}

	public override void ProvisionSchema(ILoggingProvider persist)
	{
		persist.CreateTable(tableName, columns);
	}

	public override void Flush(ILoggingProvider persist)
	{
		try
		{
			if (crawlHitBuffer.ShouldFlush)
			{
				DateTime utcNow = DateTime.UtcNow;
				persist.WriteDataRowToServer(tableName, columns, utcNow, Environment.MachineName, new object[50]
				{
					crawlHitBuffer.ContentDBHitCount, crawlHitBuffer.ContentDBSearchTime, crawlHitBuffer.VirtualServerHitCount, crawlHitBuffer.VirtualServerSearchTime, crawlHitBuffer.VirtualServerLocalCacheHitCount, crawlHitBuffer.VirtualServerLocalCacheMissCount, crawlHitBuffer.SiteCollectionHitCount, crawlHitBuffer.SiteCollectionSearchTime, crawlHitBuffer.SiteCollectionLocalCacheHitCount, crawlHitBuffer.SiteCollectionLocalCacheMissCount,
					crawlHitBuffer.SiteCollectionGlobalCacheHitCount, crawlHitBuffer.SiteCollectionGlobalCacheMissCount, crawlHitBuffer.SiteHitCount, crawlHitBuffer.SiteSearchTime, crawlHitBuffer.SiteLocalCacheHitCount, crawlHitBuffer.SiteLocalCacheMissCount, crawlHitBuffer.SiteGlobalCacheHitCount, crawlHitBuffer.SiteGlobalCacheMissCount, crawlHitBuffer.ListHitCount, crawlHitBuffer.ListSearchTime,
					crawlHitBuffer.ListLocalCacheHitCount, crawlHitBuffer.ListLocalCacheMissCount, crawlHitBuffer.ListGlobalCacheHitCount, crawlHitBuffer.ListGlobalCacheMissCount, crawlHitBuffer.FolderHitCount, crawlHitBuffer.FolderSearchTime, crawlHitBuffer.ListItemHitCount, crawlHitBuffer.ListItemSearchTime, crawlHitBuffer.ListItemAttachmentsHitCount, crawlHitBuffer.ListItemAttachmentSearchTime,
					crawlHitBuffer.GetRequestHitCount, crawlHitBuffer.GetRequestsSearchTime, crawlHitBuffer.VirtualServerIISLatency, crawlHitBuffer.VirtualServerSPRequestDuration, crawlHitBuffer.ContentDBIISLatency, crawlHitBuffer.ContentDBSPRequestDuration, crawlHitBuffer.SiteCollectionIISLatency, crawlHitBuffer.SiteCollectionSPRequestDuration, crawlHitBuffer.SiteIISLatency, crawlHitBuffer.SiteSPRequestDuration,
					crawlHitBuffer.ListIISLatency, crawlHitBuffer.ListSPRequestDuration, crawlHitBuffer.FolderIISLatency, crawlHitBuffer.FolderSPRequestDuration, crawlHitBuffer.ListItemIISLatency, crawlHitBuffer.ListItemSPRequestDuration, crawlHitBuffer.ListItemAttachmentIISLatency, crawlHitBuffer.ListItemAttachmentSPRequestDuration, crawlHitBuffer.GetRequestIISLatency, crawlHitBuffer.GetRequestSPRequestDuration
				});
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2144156u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to flush CrawlerHit monitoring data. {0}", new object[1] { ex.ToString() }));
			throw;
		}
		crawlHitBuffer.Reset();
	}

	protected override void AttachParserEventHandlers(MicrosoftSharePointProductsSharePointServerSearchTraceEventParser parser)
	{
		parser.CrawlerHit += onCrawlerHit;
	}

	private void AddMetricsToBuffer(ref int HitCount, ref int SearchTime, ref int IISLatencyTime, ref int SPRequestDurationTime, CrawlerHitTraceEvent e)
	{
		HitCount++;
		SearchTime += e.TimeSpentBySearch;
		IISLatencyTime += e.IISLatency;
		SPRequestDurationTime += e.SPRequestDuration;
	}

	private void onCrawlerHit(CrawlerHitTraceEvent e)
	{
		try
		{
			switch (e.Type)
			{
			case 1:
				AddMetricsToBuffer(ref crawlHitBuffer.VirtualServerHitCount, ref crawlHitBuffer.VirtualServerSearchTime, ref crawlHitBuffer.VirtualServerIISLatency, ref crawlHitBuffer.VirtualServerSPRequestDuration, e);
				break;
			case 2:
				AddMetricsToBuffer(ref crawlHitBuffer.ContentDBHitCount, ref crawlHitBuffer.ContentDBSearchTime, ref crawlHitBuffer.ContentDBIISLatency, ref crawlHitBuffer.ContentDBSPRequestDuration, e);
				break;
			case 3:
				AddMetricsToBuffer(ref crawlHitBuffer.SiteCollectionHitCount, ref crawlHitBuffer.SiteCollectionSearchTime, ref crawlHitBuffer.SiteCollectionIISLatency, ref crawlHitBuffer.SiteCollectionSPRequestDuration, e);
				break;
			case 4:
				AddMetricsToBuffer(ref crawlHitBuffer.SiteHitCount, ref crawlHitBuffer.SiteSearchTime, ref crawlHitBuffer.SiteIISLatency, ref crawlHitBuffer.SiteSPRequestDuration, e);
				break;
			case 5:
				AddMetricsToBuffer(ref crawlHitBuffer.ListHitCount, ref crawlHitBuffer.ListSearchTime, ref crawlHitBuffer.ListIISLatency, ref crawlHitBuffer.ListSPRequestDuration, e);
				break;
			case 6:
				AddMetricsToBuffer(ref crawlHitBuffer.FolderHitCount, ref crawlHitBuffer.FolderSearchTime, ref crawlHitBuffer.FolderIISLatency, ref crawlHitBuffer.FolderSPRequestDuration, e);
				break;
			case 7:
				AddMetricsToBuffer(ref crawlHitBuffer.ListItemHitCount, ref crawlHitBuffer.ListItemSearchTime, ref crawlHitBuffer.ListItemIISLatency, ref crawlHitBuffer.ListItemSPRequestDuration, e);
				break;
			case 8:
				AddMetricsToBuffer(ref crawlHitBuffer.ListItemAttachmentsHitCount, ref crawlHitBuffer.ListItemAttachmentSearchTime, ref crawlHitBuffer.ListItemAttachmentIISLatency, ref crawlHitBuffer.ListItemAttachmentSPRequestDuration, e);
				break;
			case 101:
				AddMetricsToBuffer(ref crawlHitBuffer.GetRequestHitCount, ref crawlHitBuffer.GetRequestsSearchTime, ref crawlHitBuffer.GetRequestIISLatency, ref crawlHitBuffer.GetRequestSPRequestDuration, e);
				break;
			case 201:
				crawlHitBuffer.VirtualServerLocalCacheHitCount++;
				break;
			case 202:
				crawlHitBuffer.VirtualServerLocalCacheMissCount++;
				break;
			case 203:
				crawlHitBuffer.SiteCollectionLocalCacheHitCount++;
				break;
			case 204:
				crawlHitBuffer.SiteCollectionLocalCacheMissCount++;
				break;
			case 205:
				crawlHitBuffer.SiteCollectionGlobalCacheHitCount++;
				break;
			case 206:
				crawlHitBuffer.SiteCollectionGlobalCacheMissCount++;
				break;
			case 207:
				crawlHitBuffer.SiteLocalCacheHitCount++;
				break;
			case 208:
				crawlHitBuffer.SiteLocalCacheMissCount++;
				break;
			case 209:
				crawlHitBuffer.SiteGlobalCacheHitCount++;
				break;
			case 210:
				crawlHitBuffer.SiteGlobalCacheMissCount++;
				break;
			case 211:
				crawlHitBuffer.ListLocalCacheHitCount++;
				break;
			case 212:
				crawlHitBuffer.ListLocalCacheMissCount++;
				break;
			case 213:
				crawlHitBuffer.ListGlobalCacheHitCount++;
				break;
			case 214:
				crawlHitBuffer.ListGlobalCacheMissCount++;
				break;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2144157u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "onCrawlerHit(): Failed to read crawl trace monitoring data. {0}", new object[1] { ex.ToString() }));
			return;
		}
		crawlHitBuffer.ShouldFlush = true;
	}
}
