using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Events;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class CrawlerPingTraceAggregator : CrawlerTraceAggregator<CrawlerPingDataBuffer>
{
	private string tableName = "Search_CrawlDocumentsCommitted";

	private List<SPColumnDefinition> columnCache = new List<SPColumnDefinition>();

	private Dictionary<Guid, Dictionary<int, Guid>> bufferMap;

	private IList<SPColumnDefinition> columns
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			if (columnCache.Count == 0)
			{
				columnCache.Add(new SPColumnDefinition("ApplicationId", SqlDbType.UniqueIdentifier));
				columnCache.Add(new SPColumnDefinition("CrawlComponentId", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("DocumentsCommitted", SqlDbType.Int));
			}
			return columnCache;
		}
	}

	public CrawlerPingTraceAggregator()
	{
		bufferMap = new Dictionary<Guid, Dictionary<int, Guid>>();
	}

	public override void ProvisionSchema(ILoggingProvider persist)
	{
		persist.CreateTable(tableName, columns);
	}

	public override void Flush(ILoggingProvider persist)
	{
		CrawlerPingDataBuffer crawlerPingDataBuffer = null;
		try
		{
			while ((crawlerPingDataBuffer = PopNextReadyBuffer()) != null)
			{
				DateTime eventTime = crawlerPingDataBuffer.EventTime;
				eventTime = new DateTime(eventTime.Year, eventTime.Month, eventTime.Day, eventTime.Hour, eventTime.Minute, 0, DateTimeKind.Utc);
				persist.WriteDataRowToServer(tableName, columns, eventTime, Environment.MachineName, new object[3] { crawlerPingDataBuffer.ApplicationId, crawlerPingDataBuffer.CrawlComponentId, crawlerPingDataBuffer.DocumentsCommitted });
			}
		}
		catch (Exception ex)
		{
			if (crawlerPingDataBuffer != null)
			{
				PushBackReadyBuffer(crawlerPingDataBuffer);
			}
			ULS.SendTraceTag(1684829495u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to flush crawl trace monitoring data. {0}", new object[1] { ex.ToString() }));
			throw;
		}
	}

	protected override void AttachParserEventHandlers(MicrosoftSharePointProductsSharePointServerSearchTraceEventParser parser)
	{
		parser.CrawlerPing += onCrawlerPing;
	}

	private void onCrawlerPing(CrawlerPingTraceEvent e)
	{
		AccessActiveBuffers(delegate(Dictionary<Guid, CrawlerPingDataBuffer> activeBuffers)
		{
			try
			{
				Dictionary<int, Guid> value = null;
				Guid searchApplicationIdFromName = GetSearchApplicationIdFromName(e.ApplicationId);
				if (searchApplicationIdFromName == Guid.Empty)
				{
					ULS.SendTraceTag(1684829496u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "onCrawlerPing(): Failed to retrieve search service application id. Application name: {0}", new object[1] { e.ApplicationId }));
				}
				Guid value2 = Guid.Empty;
				if (!bufferMap.TryGetValue(searchApplicationIdFromName, out value))
				{
					value = new Dictionary<int, Guid>();
					bufferMap[searchApplicationIdFromName] = value;
				}
				if (!value.TryGetValue(e.CrawlComponentId, out value2))
				{
					value2 = Guid.NewGuid();
					value[e.CrawlComponentId] = value2;
				}
				CrawlerPingDataBuffer value3 = null;
				if (!activeBuffers.TryGetValue(value2, out value3))
				{
					value3 = (activeBuffers[value2] = new CrawlerPingDataBuffer());
				}
				value3.ApplicationId = searchApplicationIdFromName;
				value3.CrawlComponentId = e.CrawlComponentId;
				value3.DocumentsCommitted += e.DocCommitTracesSent;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1684829497u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "onCrawlerPing(): Failed to read crawl trace monitoring data. {0}", new object[1] { ex.ToString() }));
				throw;
			}
		});
	}
}
