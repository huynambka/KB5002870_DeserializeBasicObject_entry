using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using BihConsumerInterop;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

internal sealed class ClicksQueue : IDisposable
{
	private const int DefaultQueryCulture = 1033;

	private const int FlushManually = -1;

	private const int BackOffTime = 500;

	private const int MaxTries = 10;

	private object m_ClicksTableLock = new object();

	private DataTable m_ClicksTable = new DataTable();

	private int m_col_InternalLinksDB;

	private int m_col_PageImpressionId;

	private int m_col_PartitionBucket;

	private int m_col_BlockType;

	private int m_col_ResultPosition;

	private int m_col_SubResultIndex;

	private int m_col_ClickType;

	private int m_col_ClickTime;

	private object m_O14ClicksTableLock = new object();

	private DataTable m_O14ClicksTable = new DataTable();

	private int m_col_O14InternalLinksDB;

	private int m_col_O14QueryString;

	private int m_col_O14QueryHash;

	private int m_col_O14PartitionBucket;

	private int m_col_O14ResultPosition;

	private int m_col_O14SearchTime;

	private int m_col_O14ClickTime;

	private int m_col_O14ClickType;

	private int m_col_O14TenantId;

	private int m_col_O14SiteId;

	private int m_col_O14UserName;

	private int m_col_O14SourceId;

	private SearchServiceApplication m_searchApp;

	private QueryLogSettings m_queryLogSettings;

	private CrcComputation crc = new CrcComputation();

	private Thread m_queueWatcher;

	private bool m_disposed;

	private int m_maxQueueLength;

	private int m_maxInsertDelay;

	private QueryLogDailyLimit m_ClicksDailyLimit = new QueryLogDailyLimit();

	private static BihConsumerInterop.BihConsumerRetail bihConsumer = new BihConsumerInterop.BihConsumerRetail("", "ClickQueryLogger");

	public int MaxQueueLength
	{
		get
		{
			BihConsumerInterop.BehaviorPointData behaviorPointData = bihConsumer.BehaveAndGetData("ClicksQueue_MaxQueueLength");
			if (behaviorPointData != null && behaviorPointData.IntData.HasValue)
			{
				return behaviorPointData.IntData.Value;
			}
			return m_maxQueueLength;
		}
	}

	public int MaxInsertDelayMilliseconds => m_maxInsertDelay;

	public int QueueLength
	{
		get
		{
			lock (m_ClicksTableLock)
			{
				lock (m_O14ClicksTableLock)
				{
					return Math.Max(m_ClicksTable.Rows.Count, m_O14ClicksTable.Rows.Count);
				}
			}
		}
	}

	internal ClicksQueue(SearchServiceApplication searchApp)
		: this(searchApp, -1, -1)
	{
	}

	internal ClicksQueue(SearchServiceApplication searchApp, int maxQueueLength, int maxInsertDelay)
	{
		m_searchApp = searchApp;
		m_queryLogSettings = new QueryLogSettings(m_searchApp);
		m_maxQueueLength = maxQueueLength;
		m_maxInsertDelay = maxInsertDelay;
		m_col_InternalLinksDB = m_ClicksTable.Columns.Add("internalLinksDB", typeof(Guid)).Ordinal;
		m_col_PageImpressionId = m_ClicksTable.Columns.Add("pageImpressionId", typeof(long)).Ordinal;
		m_col_PartitionBucket = m_ClicksTable.Columns.Add("partitionBucket", typeof(short)).Ordinal;
		m_col_BlockType = m_ClicksTable.Columns.Add("blockType", typeof(byte)).Ordinal;
		m_col_ResultPosition = m_ClicksTable.Columns.Add("resultPosition", typeof(int)).Ordinal;
		m_col_SubResultIndex = m_ClicksTable.Columns.Add("subResultIndex", typeof(byte)).Ordinal;
		m_col_ClickType = m_ClicksTable.Columns.Add("clickType", typeof(byte)).Ordinal;
		m_col_ClickTime = m_ClicksTable.Columns.Add("clickTime", typeof(DateTime)).Ordinal;
		m_col_O14InternalLinksDB = m_O14ClicksTable.Columns.Add("internalLinksDB", typeof(Guid)).Ordinal;
		m_col_O14QueryString = m_O14ClicksTable.Columns.Add("queryString", typeof(string)).Ordinal;
		m_col_O14QueryHash = m_O14ClicksTable.Columns.Add("queryHash", typeof(int)).Ordinal;
		m_col_O14PartitionBucket = m_O14ClicksTable.Columns.Add("partitionBucket", typeof(short)).Ordinal;
		m_col_O14ResultPosition = m_O14ClicksTable.Columns.Add("resultPosition", typeof(int)).Ordinal;
		m_col_O14SearchTime = m_O14ClicksTable.Columns.Add("searchTime", typeof(DateTime)).Ordinal;
		m_col_O14ClickTime = m_O14ClicksTable.Columns.Add("clickTime", typeof(DateTime)).Ordinal;
		m_col_O14ClickType = m_O14ClicksTable.Columns.Add("clickType", typeof(byte)).Ordinal;
		m_col_O14TenantId = m_O14ClicksTable.Columns.Add("tenantId", typeof(Guid)).Ordinal;
		m_col_O14SiteId = m_O14ClicksTable.Columns.Add("siteGuid", typeof(Guid)).Ordinal;
		m_col_O14UserName = m_O14ClicksTable.Columns.Add("userName", typeof(string)).Ordinal;
		m_col_O14SourceId = m_O14ClicksTable.Columns.Add("sourceId", typeof(Guid)).Ordinal;
		if (m_maxInsertDelay > 0)
		{
			try
			{
				m_queueWatcher = new Thread(WatchQueue);
				m_queueWatcher.Start();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(299101u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Could not start thread to log clicks to database:" + ex.Message);
				m_queueWatcher = null;
			}
		}
		crc.InitInternalTables();
	}

	internal bool IsDailyLimitExceeded(Guid tenantId)
	{
		if (m_ClicksDailyLimit.IsLimitExceeded(m_queryLogSettings.TenantDailyLimit, tenantId))
		{
			return true;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		if (!m_disposed)
		{
			if (m_queueWatcher != null)
			{
				m_queueWatcher.Abort();
				m_queueWatcher = null;
			}
			m_ClicksTable.Dispose();
			m_O14ClicksTable.Dispose();
		}
		m_disposed = true;
	}

	public void AddClick(QueryLogPageClick click)
	{
		int queueLength;
		try
		{
			_ = click.ClickTime;
			click.ClickTime = click.ClickTime.ToUniversalTime();
			lock (m_ClicksTableLock)
			{
				DataRow dataRow = m_ClicksTable.NewRow();
				dataRow[m_col_InternalLinksDB] = Guid.Empty;
				dataRow[m_col_PageImpressionId] = click.PageImpressionId;
				dataRow[m_col_PartitionBucket] = click.PartitionBucket;
				dataRow[m_col_BlockType] = click.BlockType;
				dataRow[m_col_ResultPosition] = click.ResultPosition;
				dataRow[m_col_SubResultIndex] = click.SubResultIndex;
				dataRow[m_col_ClickType] = (byte)click.ClickType;
				dataRow[m_col_ClickTime] = click.ClickTime;
				m_ClicksTable.Rows.Add(dataRow);
			}
			queueLength = QueueLength;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(299102u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Could not Add Query Info to the queue:" + ex.ToString());
			throw;
		}
		if ((MaxQueueLength != -1 && queueLength >= MaxQueueLength) || m_maxInsertDelay == 0)
		{
			FlushToDatabase();
		}
	}

	public void AddO14Click(QueryInfo clickInfo)
	{
		if (clickInfo == null || (!string.IsNullOrEmpty(clickInfo.UserName) && clickInfo.UserName.Length > 256) || clickInfo.Location.Equals("LocalPeopleSearchIndex", StringComparison.Ordinal))
		{
			return;
		}
		int queueLength;
		try
		{
			_ = clickInfo.ClickTime;
			clickInfo.ClickTime = clickInfo.ClickTime.ToUniversalTime();
			_ = clickInfo.SearchTime;
			clickInfo.SearchTime = clickInfo.SearchTime.ToUniversalTime();
			int lCID = 1033;
			if (!string.IsNullOrEmpty(clickInfo.QueryCulture))
			{
				CultureInfo cultureInfo = null;
				try
				{
					cultureInfo = new CultureInfo(clickInfo.QueryCulture);
					lCID = cultureInfo.LCID;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2213333u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "AddO14Click::Constructing CultureInfo from '{0}' failed: {1}", clickInfo.QueryCulture, ex);
				}
			}
			int hash = QueryLogUtility.GetHash(crc, clickInfo.QueryString, lCID);
			Guid guid = clickInfo.TenantId;
			if (guid == Guid.Empty)
			{
				guid = SPServiceApplicationUtilities.DefaultPartitionId;
			}
			lock (m_O14ClicksTableLock)
			{
				DataRow dataRow = m_O14ClicksTable.NewRow();
				dataRow[m_col_O14InternalLinksDB] = Guid.Empty;
				dataRow[m_col_O14QueryString] = clickInfo.QueryString;
				dataRow[m_col_O14QueryHash] = hash;
				dataRow[m_col_O14PartitionBucket] = QueryLogUtility.GetPartitionBucket(hash);
				dataRow[m_col_O14ResultPosition] = clickInfo.ClickedUrlRank - 1;
				dataRow[m_col_O14SearchTime] = clickInfo.SearchTime;
				dataRow[m_col_O14ClickTime] = clickInfo.ClickTime;
				dataRow[m_col_O14ClickType] = (byte)0;
				dataRow[m_col_O14TenantId] = guid;
				dataRow[m_col_O14SiteId] = clickInfo.SiteGuid;
				dataRow[m_col_O14UserName] = clickInfo.UserName;
				dataRow[m_col_O14SourceId] = Source.LocalSharePointSourceId;
				m_O14ClicksTable.Rows.Add(dataRow);
			}
			queueLength = QueueLength;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(2213334u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Could not Add O14 Click Info to the queue:" + ex2.ToString());
			throw;
		}
		if ((MaxQueueLength != -1 && queueLength >= MaxQueueLength) || m_maxInsertDelay == 0)
		{
			FlushToDatabase();
		}
	}

	internal void FlushToDatabase()
	{
		m_queryLogSettings.Refresh();
		if (m_queryLogSettings.QLogEnabled && !m_queryLogSettings.LinksStoreRepartitioningInProgress)
		{
			PageImpressionQueue.FlushToDatabase(m_queryLogSettings, GetTable(ref m_ClicksTable, m_ClicksTableLock), "MSSQLogPageClick", copyPartitionBucket: true);
			PageImpressionQueue.FlushToDatabase(m_queryLogSettings, GetTable(ref m_O14ClicksTable, m_O14ClicksTableLock), "MSSQLogO14PageClick", copyPartitionBucket: false);
		}
	}

	private void WatchQueue()
	{
		while (true)
		{
			Thread.Sleep(m_maxInsertDelay);
			try
			{
				if (QueueLength > 0)
				{
					FlushToDatabase();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(299103u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Query log queue failed to flush records to database: " + ex.Message);
			}
		}
	}

	private static DataTable GetTable(ref DataTable sharedTable, object tableLock)
	{
		lock (tableLock)
		{
			DataTable result = sharedTable;
			sharedTable = ((sharedTable == null) ? null : sharedTable.Clone());
			return result;
		}
	}
}
