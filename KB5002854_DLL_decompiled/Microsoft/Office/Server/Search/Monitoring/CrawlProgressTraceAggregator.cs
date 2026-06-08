using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Events;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class CrawlProgressTraceAggregator : CrawlerTraceAggregator<CrawlProgressDataBuffer>
{
	private string tableName = "Search_CrawlProgress";

	private List<SPColumnDefinition> columnCache = new List<SPColumnDefinition>();

	private Dictionary<Guid, Dictionary<string, Guid>> bufferMap;

	private IList<SPColumnDefinition> columns
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			if (columnCache.Count == 0)
			{
				columnCache.Add(new SPColumnDefinition("ApplicationId", SqlDbType.UniqueIdentifier));
				columnCache.Add(new SPColumnDefinition("DBComponent", SqlDbType.NVarChar, 256));
				columnCache.Add(new SPColumnDefinition("DocCount", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("DocCountIncludingPendingDeletes", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("LinksToBeProcessed", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("TransactionsQueued", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ContinuousCrawl1DocsInQueue", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("ContinuousCrawl2DocsInQueue", SqlDbType.Int));
			}
			return columnCache;
		}
	}

	public CrawlProgressTraceAggregator()
	{
		bufferMap = new Dictionary<Guid, Dictionary<string, Guid>>();
	}

	public override void ProvisionSchema(ILoggingProvider persist)
	{
		persist.CreateTable(tableName, columns);
	}

	public override void Flush(ILoggingProvider persist)
	{
		CrawlProgressDataBuffer crawlProgressDataBuffer = null;
		try
		{
			while ((crawlProgressDataBuffer = PopNextReadyBuffer()) != null)
			{
				DateTime eventTime = crawlProgressDataBuffer.EventTime;
				eventTime = new DateTime(eventTime.Year, eventTime.Month, eventTime.Day, eventTime.Hour, eventTime.Minute, 0, DateTimeKind.Utc);
				persist.WriteDataRowToServer(tableName, columns, eventTime, Environment.MachineName, new object[8] { crawlProgressDataBuffer.ApplicationId, crawlProgressDataBuffer.DBComponent, crawlProgressDataBuffer.DocCount, crawlProgressDataBuffer.DocCountIncludingPendingDeletes, crawlProgressDataBuffer.LinksToBeProcessed, crawlProgressDataBuffer.TransactionsQueued, crawlProgressDataBuffer.ContinuousCrawl1DocsInQueue, crawlProgressDataBuffer.ContinuousCrawl2DocsInQueue });
			}
		}
		catch (Exception ex)
		{
			if (crawlProgressDataBuffer != null)
			{
				PushBackReadyBuffer(crawlProgressDataBuffer);
			}
			ULS.SendTraceTag(1684829744u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to flush crawl trace monitoring data. {0}", new object[1] { ex.ToString() }));
			throw;
		}
	}

	protected override void AttachParserEventHandlers(MicrosoftSharePointProductsSharePointServerSearchTraceEventParser parser)
	{
		parser.CrawlProgress += onCrawlProgress;
	}

	private void onCrawlProgress(CrawlProgressTraceEvent e)
	{
		AccessActiveBuffers(delegate(Dictionary<Guid, CrawlProgressDataBuffer> activeBuffers)
		{
			try
			{
				Dictionary<string, Guid> value = null;
				Guid searchApplicationIdFromName = GetSearchApplicationIdFromName(e.ApplicationId);
				if (searchApplicationIdFromName == Guid.Empty)
				{
					ULS.SendTraceTag(1684829745u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "onCrawlProgress(): Failed to retrieve search service application id. Application name: {0}", new object[1] { e.ApplicationId }));
				}
				Guid value2 = Guid.Empty;
				if (!bufferMap.TryGetValue(searchApplicationIdFromName, out value))
				{
					value = new Dictionary<string, Guid>();
					bufferMap[searchApplicationIdFromName] = value;
				}
				if (!value.TryGetValue(e.DBComponent, out value2))
				{
					value2 = Guid.NewGuid();
					value[e.DBComponent] = value2;
				}
				CrawlProgressDataBuffer value3 = null;
				if (!activeBuffers.TryGetValue(value2, out value3))
				{
					value3 = (activeBuffers[value2] = new CrawlProgressDataBuffer());
				}
				value3.ApplicationId = searchApplicationIdFromName;
				value3.DBComponent = e.DBComponent;
				value3.DocCount = e.DocCount;
				value3.DocCountIncludingPendingDeletes = e.DocCountIncludingPendingDeletes;
				value3.LinksToBeProcessed = e.LinksToBeProcessed;
				value3.TransactionsQueued = e.TransactionsQueued;
				value3.ContinuousCrawl1DocsInQueue = e.ContinuousCrawl1DocsInQueue;
				value3.ContinuousCrawl2DocsInQueue = e.ContinuousCrawl2DocsInQueue;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1684829746u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "onCrawlProgress(): Failed to read crawl trace monitoring data. {0}", new object[1] { ex.ToString() }));
				throw;
			}
		});
	}
}
