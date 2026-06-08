using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Events;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class CrawlCurrentLoadTraceAggregator : CrawlerTraceAggregator<CrawlCurrentLoadDataBuffer>
{
	private const long MAX_POSSIBLE_VALUE_PER_COMPONENT = 100000L;

	private string tableName = "Search_CrawlLoad";

	private List<SPColumnDefinition> columnCache = new List<SPColumnDefinition>();

	private int GUID_LENGTH;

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
			if (columnCache.Count == 0)
			{
				columnCache.Add(new SPColumnDefinition("CrawlComponentId", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("CrawlId", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("GathererDelayed", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("GathererTransactionsStarted", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("GathererTransactionsBeingFiltered", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("GathererInProgress", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("GathererCompleteTransactions", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("CTSSubmitted", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("WaitingInContentPlugin", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("SubmittedToSPO", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("WaitingInAzurePlugin", SqlDbType.Int));
				columnCache.Add(new SPColumnDefinition("WaitingInAzurePluginThrottling", SqlDbType.Int));
			}
			return columnCache;
		}
	}

	public CrawlCurrentLoadTraceAggregator()
	{
		GUID_LENGTH = Guid.NewGuid().ToString().Length;
	}

	public override void ProvisionSchema(ILoggingProvider persist)
	{
		persist.CreateTable(tableName, columns);
	}

	public override void Flush(ILoggingProvider persist)
	{
		CrawlCurrentLoadDataBuffer crawlCurrentLoadDataBuffer = null;
		try
		{
			while ((crawlCurrentLoadDataBuffer = PopNextReadyBuffer()) != null)
			{
				DateTime utcNow = DateTime.UtcNow;
				persist.WriteDataRowToServer(tableName, columns, utcNow, Environment.MachineName, new object[12]
				{
					0,
					0,
					(crawlCurrentLoadDataBuffer.Delayed >= 0) ? crawlCurrentLoadDataBuffer.Delayed : 0,
					(crawlCurrentLoadDataBuffer.Started >= 0) ? crawlCurrentLoadDataBuffer.Started : 0,
					(crawlCurrentLoadDataBuffer.Filtering >= 0) ? crawlCurrentLoadDataBuffer.Filtering : 0,
					(crawlCurrentLoadDataBuffer.InProgress >= 0) ? crawlCurrentLoadDataBuffer.InProgress : 0,
					(crawlCurrentLoadDataBuffer.Completed >= 0) ? crawlCurrentLoadDataBuffer.Completed : 0,
					(crawlCurrentLoadDataBuffer.CTSSubmitted >= 0) ? crawlCurrentLoadDataBuffer.CTSSubmitted : 0,
					(crawlCurrentLoadDataBuffer.WaitingInContentPlugin >= 0) ? crawlCurrentLoadDataBuffer.WaitingInContentPlugin : 0,
					(crawlCurrentLoadDataBuffer.SubmittedToSPO >= 0) ? crawlCurrentLoadDataBuffer.SubmittedToSPO : 0,
					(crawlCurrentLoadDataBuffer.WaitingInAzurePlugin >= 0) ? crawlCurrentLoadDataBuffer.WaitingInAzurePlugin : 0,
					(crawlCurrentLoadDataBuffer.WaitingInAzurePluginThrottling >= 0) ? crawlCurrentLoadDataBuffer.WaitingInAzurePluginThrottling : 0
				});
			}
		}
		catch (Exception ex)
		{
			if (crawlCurrentLoadDataBuffer != null)
			{
				PushBackReadyBuffer(crawlCurrentLoadDataBuffer);
			}
			ULS.SendTraceTag(2144154u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to flush CrawlCurrentLoad monitoring data. {0}", new object[1] { ex.ToString() }));
			throw;
		}
	}

	protected override void AttachParserEventHandlers(MicrosoftSharePointProductsSharePointServerSearchTraceEventParser parser)
	{
		parser.CrawlCurrentLoad += onCrawlCurrentLoad;
	}

	private void onCrawlCurrentLoad(CrawlCurrentLoadTraceEvent e)
	{
		AccessActiveBuffers(delegate(Dictionary<Guid, CrawlCurrentLoadDataBuffer> activeBuffers)
		{
			try
			{
				if (e.Buffer1 != 0 || e.Buffer2 != 0 || e.Buffer3 != 0 || e.Buffer4 != 0 || e.Buffer5 != 0)
				{
					string text = e.Identity2;
					if (text.Length > GUID_LENGTH)
					{
						text = text.Substring(0, GUID_LENGTH);
					}
					Guid searchApplicationIdFromName = GetSearchApplicationIdFromName(text);
					if (searchApplicationIdFromName == Guid.Empty)
					{
						ULS.SendTraceTag(2188815u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "onCrawlCurrentLoad(): Failed to retrieve search service application id. Application name: {0}", new object[1] { e.Identity2 }));
					}
					if (!activeBuffers.TryGetValue(searchApplicationIdFromName, out var value))
					{
						value = (activeBuffers[searchApplicationIdFromName] = new CrawlCurrentLoadDataBuffer());
						value.ApplicationId = searchApplicationIdFromName;
					}
					if ((long)e.Buffer1 <= 100000L && (long)e.Buffer2 <= 100000L && (long)e.Buffer3 <= 100000L && (long)e.Buffer4 <= 100000L && (long)e.Buffer5 <= 100000L)
					{
						if (e.Identity1 == "Gatherer")
						{
							if (e.Buffer1 >= 0)
							{
								value.Delayed = e.Buffer1;
							}
							if (e.Buffer2 >= 0)
							{
								value.Started = e.Buffer2;
							}
							if (e.Buffer3 >= 0)
							{
								value.Filtering = e.Buffer3;
							}
							if (e.Buffer4 >= 0)
							{
								value.InProgress = e.Buffer4;
							}
							if (e.Buffer5 >= 0)
							{
								value.Completed = e.Buffer5;
							}
						}
						else if (e.Identity1 == "ContentPlugin")
						{
							if (e.Buffer1 >= 0)
							{
								value.CTSSubmitted = e.Buffer1;
							}
							if (e.Buffer2 >= 0)
							{
								value.WaitingInContentPlugin = e.Buffer2;
							}
						}
						else if (e.Identity1 == "AzurePlugin")
						{
							if (e.Buffer1 >= 0)
							{
								value.SubmittedToSPO = e.Buffer1;
							}
							if (e.Buffer2 >= 0)
							{
								value.WaitingInAzurePlugin = e.Buffer2;
							}
							if (e.Buffer3 >= 0)
							{
								value.WaitingInAzurePluginThrottling = e.Buffer3;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2144155u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "onCrawlCurrentLoad(): Failed to read crawl load monitoring data. {0}", new object[1] { ex.ToString() }));
			}
		});
	}
}
