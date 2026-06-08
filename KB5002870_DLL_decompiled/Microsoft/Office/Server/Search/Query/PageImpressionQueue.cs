using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using BihConsumerInterop;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

internal sealed class PageImpressionQueue : IDisposable
{
	internal const int MaxCharactersInDYM = 256;

	internal const int MaxCharactersInUserName = 256;

	internal const int MaxCharactersInUrl = 4000;

	internal const int MaxCharactersInTitle = 1500;

	internal const int MaxCharactersInRefiners = 256;

	private const int MaxCharactersInBestBetTitle = 100;

	private const int FlushManually = -1;

	private const int IdAllocationSize = 1000;

	private const int BackOffTime = 500;

	private const int MaxTries = 10;

	private object m_PageImpressionTableLock = new object();

	private DataTable m_PageImpressionTable = new DataTable();

	private int m_colPIT_InternalLinksDB;

	private int m_colPIT_PageImpressionId;

	private int m_colPIT_QueryHash;

	private int m_colPIT_PartitionBucket;

	private int m_colPIT_QueryString;

	private int m_colPIT_BasePageImpressionId;

	private int m_colPIT_SearchTime;

	private int m_colPIT_SiteGuid;

	private int m_colPIT_WebGuid;

	private int m_colPIT_AdvancedSearch;

	private int m_colPIT_SuggestedQuery;

	private int m_colPIT_DidYouMean;

	private int m_colPIT_Continued;

	private int m_colPIT_Lcid;

	private int m_colPIT_SessionId;

	private int m_colPIT_UserName;

	private int m_colPIT_TenantId;

	private int m_colPIT_ClientType;

	private int m_colPIT_OriginalSourceId;

	private int m_colPIT_Refiners;

	private object m_PageImpressionQueryRuleTableLock = new object();

	private DataTable m_PageImpressionQueryRuleTable = new DataTable();

	private int m_colPIQR_InternalLinksDB;

	private int m_colPIQR_PageImpressionId;

	private int m_colPIQR_PartitionBucket;

	private int m_colPIQR_QueryRuleId;

	private object m_PageImpressionBlockTableLock = new object();

	private DataTable m_PageImpressionBlockTable = new DataTable();

	private int m_colPIB_InternalLinksDB;

	private int m_colPIB_PageImpressionId;

	private int m_colPIB_PartitionBucket;

	private int m_colPIB_BlockSet;

	private int m_colPIB_BlockType;

	private int m_colPIB_BlockPosition;

	private int m_colPIB_BlockId;

	private int m_colPIB_TotalResultsCount;

	private int m_colPIB_ResultsOrder;

	private int m_colPIB_QueryConditionRuleType;

	private int m_colPIB_ExternalNovelOrDupe;

	private object m_PageImpressionResultTableLock = new object();

	private DataTable m_PageImpressionResultTable = new DataTable();

	private int m_colPIR_InternalLinksDB;

	private int m_colPIR_PageImpressionId;

	private int m_colPIR_PartitionBucket;

	private int m_colPIR_BlockType;

	private int m_colPIR_ResultPosition;

	private int m_colPIR_SubResultIndex;

	private int m_colPIR_Score;

	private int m_colPIR_ResultTypes;

	private int m_colPIR_DocPartitionBucketId;

	private object m_ResultDocsLock = new object();

	private DataTable m_ResultDocs = new DataTable();

	private int m_colRD_InternalLinksDB;

	private int m_colRD_Url;

	private int m_colRD_UrlHash;

	private int m_colRD_PartitionBucket;

	private int m_colRD_Title;

	private int m_colRD_TitleHash;

	private int m_colRD_QueryPartitionBucket;

	private int m_colRD_TmpSearchResultId;

	private int m_colRD_LastReference;

	private int m_colRD_TenantId;

	private object m_ResultToDocMapLock = new object();

	private DataTable m_ResultToDocMap = new DataTable();

	private int m_colRTD_InternalLinksDB;

	private int m_colRTD_TmpSearchResultId;

	private int m_colRTD_PageImpressionId;

	private int m_colRTD_PartitionBucket;

	private int m_colRTD_BlockType;

	private int m_colRTD_ResultPosition;

	private int m_colRTD_SubResultIndex;

	private SearchServiceApplication m_searchApp;

	private QueryLogSettings m_queryLogSettings;

	private Thread m_queueWatcher;

	private bool m_disposed;

	private int m_maxQueueLength;

	private int m_maxInsertDelay;

	private long m_nextId;

	private int m_idsAllocated;

	private object m_idSync = new object();

	private CrcComputation crc = new CrcComputation();

	private BinaryWriter m_binaryWriter;

	private MemoryStream m_memoryStream;

	private static BihConsumerInterop.BihConsumerRetail bihConsumer = new BihConsumerInterop.BihConsumerRetail("", "PageImpressionQueryLogger");

	public int MaxQueueLength
	{
		get
		{
			BihConsumerInterop.BehaviorPointData behaviorPointData = bihConsumer.BehaveAndGetData("PageImpressionQueue_MaxQueueLength");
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
			lock (m_PageImpressionTableLock)
			{
				return m_PageImpressionTable.Rows.Count;
			}
		}
	}

	private byte[] ConvertResultTypesToBinary(List<int> resultTypes)
	{
		m_memoryStream.SetLength(0L);
		foreach (int resultType in resultTypes)
		{
			m_binaryWriter.Write(resultType);
		}
		return m_memoryStream.ToArray();
	}

	internal PageImpressionQueue(SearchServiceApplication searchApp)
		: this(searchApp, -1, -1)
	{
	}

	internal PageImpressionQueue(SearchServiceApplication searchApp, int maxQueueLength, int maxInsertDelay)
	{
		m_searchApp = searchApp;
		m_queryLogSettings = new QueryLogSettings(m_searchApp);
		m_maxQueueLength = maxQueueLength;
		m_maxInsertDelay = maxInsertDelay;
		m_colPIT_InternalLinksDB = m_PageImpressionTable.Columns.Add("internalLinksDB", typeof(Guid)).Ordinal;
		m_colPIT_PageImpressionId = m_PageImpressionTable.Columns.Add("pageImpressionId", typeof(long)).Ordinal;
		m_colPIT_QueryHash = m_PageImpressionTable.Columns.Add("queryHash", typeof(int)).Ordinal;
		m_colPIT_PartitionBucket = m_PageImpressionTable.Columns.Add("partitionBucket", typeof(short)).Ordinal;
		m_colPIT_QueryString = m_PageImpressionTable.Columns.Add("queryString", typeof(string)).Ordinal;
		m_colPIT_BasePageImpressionId = m_PageImpressionTable.Columns.Add("basePageImpressionId", typeof(long)).Ordinal;
		m_colPIT_SearchTime = m_PageImpressionTable.Columns.Add("searchTime", typeof(DateTime)).Ordinal;
		m_colPIT_SiteGuid = m_PageImpressionTable.Columns.Add("siteGuid", typeof(Guid)).Ordinal;
		m_colPIT_WebGuid = m_PageImpressionTable.Columns.Add("webGuid", typeof(Guid)).Ordinal;
		m_colPIT_AdvancedSearch = m_PageImpressionTable.Columns.Add("advancedSearch", typeof(bool)).Ordinal;
		m_colPIT_SuggestedQuery = m_PageImpressionTable.Columns.Add("suggestedQuery", typeof(bool)).Ordinal;
		m_colPIT_DidYouMean = m_PageImpressionTable.Columns.Add("didYouMean", typeof(string)).Ordinal;
		m_colPIT_Continued = m_PageImpressionTable.Columns.Add("continued", typeof(bool)).Ordinal;
		m_colPIT_Lcid = m_PageImpressionTable.Columns.Add("lcid", typeof(int)).Ordinal;
		m_colPIT_SessionId = m_PageImpressionTable.Columns.Add("sessionId", typeof(Guid)).Ordinal;
		m_colPIT_UserName = m_PageImpressionTable.Columns.Add("userName", typeof(string)).Ordinal;
		m_colPIT_TenantId = m_PageImpressionTable.Columns.Add("tenantId", typeof(Guid)).Ordinal;
		m_colPIT_ClientType = m_PageImpressionTable.Columns.Add("clientType", typeof(int)).Ordinal;
		m_colPIT_OriginalSourceId = m_PageImpressionTable.Columns.Add("originalSourceId", typeof(Guid)).Ordinal;
		m_colPIT_Refiners = m_PageImpressionTable.Columns.Add("refiners", typeof(string)).Ordinal;
		m_colPIQR_InternalLinksDB = m_PageImpressionQueryRuleTable.Columns.Add("internalLinksDB", typeof(Guid)).Ordinal;
		m_colPIQR_PageImpressionId = m_PageImpressionQueryRuleTable.Columns.Add("pageImpressionId", typeof(long)).Ordinal;
		m_colPIQR_PartitionBucket = m_PageImpressionQueryRuleTable.Columns.Add("partitionBucket", typeof(short)).Ordinal;
		m_colPIQR_QueryRuleId = m_PageImpressionQueryRuleTable.Columns.Add("queryRuleId", typeof(Guid)).Ordinal;
		m_colPIB_InternalLinksDB = m_PageImpressionBlockTable.Columns.Add("internalLinksDB", typeof(Guid)).Ordinal;
		m_colPIB_PageImpressionId = m_PageImpressionBlockTable.Columns.Add("pageImpressionId", typeof(long)).Ordinal;
		m_colPIB_PartitionBucket = m_PageImpressionBlockTable.Columns.Add("partitionBucket", typeof(short)).Ordinal;
		m_colPIB_BlockSet = m_PageImpressionBlockTable.Columns.Add("blockSet", typeof(byte)).Ordinal;
		m_colPIB_BlockType = m_PageImpressionBlockTable.Columns.Add("blockType", typeof(byte)).Ordinal;
		m_colPIB_BlockId = m_PageImpressionBlockTable.Columns.Add("blockId", typeof(Guid)).Ordinal;
		m_colPIB_BlockPosition = m_PageImpressionBlockTable.Columns.Add("blockPosition", typeof(int)).Ordinal;
		m_colPIB_TotalResultsCount = m_PageImpressionBlockTable.Columns.Add("totalResultsCount", typeof(long)).Ordinal;
		m_colPIB_ResultsOrder = m_PageImpressionBlockTable.Columns.Add("resultsOrder", typeof(byte)).Ordinal;
		m_colPIB_QueryConditionRuleType = m_PageImpressionBlockTable.Columns.Add("queryConditionRuleType", typeof(int)).Ordinal;
		m_colPIB_ExternalNovelOrDupe = m_PageImpressionBlockTable.Columns.Add("externalNovelOrDupe", typeof(byte)).Ordinal;
		m_colPIR_InternalLinksDB = m_PageImpressionResultTable.Columns.Add("internalLinksDB", typeof(Guid)).Ordinal;
		m_colPIR_PageImpressionId = m_PageImpressionResultTable.Columns.Add("pageImpressionId", typeof(long)).Ordinal;
		m_colPIR_PartitionBucket = m_PageImpressionResultTable.Columns.Add("partitionBucket", typeof(short)).Ordinal;
		m_colPIR_BlockType = m_PageImpressionResultTable.Columns.Add("blockType", typeof(byte)).Ordinal;
		m_colPIR_ResultPosition = m_PageImpressionResultTable.Columns.Add("resultPosition", typeof(int)).Ordinal;
		m_colPIR_SubResultIndex = m_PageImpressionResultTable.Columns.Add("subResultIndex", typeof(byte)).Ordinal;
		m_colPIR_Score = m_PageImpressionResultTable.Columns.Add("score", typeof(double)).Ordinal;
		m_colPIR_ResultTypes = m_PageImpressionResultTable.Columns.Add("resultTypes", typeof(byte[])).Ordinal;
		m_colPIR_DocPartitionBucketId = m_PageImpressionResultTable.Columns.Add("docPartitionBucketId", typeof(short)).Ordinal;
		m_colRD_InternalLinksDB = m_ResultDocs.Columns.Add("internalLinksDB", typeof(Guid)).Ordinal;
		m_colRD_Url = m_ResultDocs.Columns.Add("url", typeof(string)).Ordinal;
		m_colRD_UrlHash = m_ResultDocs.Columns.Add("urlHash", typeof(int)).Ordinal;
		m_colRD_PartitionBucket = m_ResultDocs.Columns.Add("partitionBucket", typeof(short)).Ordinal;
		m_colRD_Title = m_ResultDocs.Columns.Add("title", typeof(string)).Ordinal;
		m_colRD_TitleHash = m_ResultDocs.Columns.Add("titleHash", typeof(int)).Ordinal;
		m_colRD_QueryPartitionBucket = m_ResultDocs.Columns.Add("queryPartitionBucket", typeof(short)).Ordinal;
		m_colRD_TmpSearchResultId = m_ResultDocs.Columns.Add("tmpSearchResultId", typeof(Guid)).Ordinal;
		m_colRD_LastReference = m_ResultDocs.Columns.Add("lastReference", typeof(DateTime)).Ordinal;
		m_colRD_TenantId = m_ResultDocs.Columns.Add("tenantId", typeof(Guid)).Ordinal;
		m_colRTD_InternalLinksDB = m_ResultToDocMap.Columns.Add("internalLinksDB", typeof(Guid)).Ordinal;
		m_colRTD_TmpSearchResultId = m_ResultToDocMap.Columns.Add("tmpSearchResultId", typeof(Guid)).Ordinal;
		m_colRTD_PageImpressionId = m_ResultToDocMap.Columns.Add("pageImpressionId", typeof(long)).Ordinal;
		m_colRTD_PartitionBucket = m_ResultToDocMap.Columns.Add("partitionBucket", typeof(short)).Ordinal;
		m_colRTD_BlockType = m_ResultToDocMap.Columns.Add("blockType", typeof(byte)).Ordinal;
		m_colRTD_ResultPosition = m_ResultToDocMap.Columns.Add("resultPosition", typeof(int)).Ordinal;
		m_colRTD_SubResultIndex = m_ResultToDocMap.Columns.Add("subResultIndex", typeof(byte)).Ordinal;
		m_memoryStream = new MemoryStream();
		m_binaryWriter = new BinaryWriter(m_memoryStream);
		if (MaxInsertDelayMilliseconds > 0)
		{
			try
			{
				m_queueWatcher = new Thread(WatchQueue);
				m_queueWatcher.Start();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(299104u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Could not start thread to log queries to database:" + ex.Message);
				m_queueWatcher = null;
			}
		}
		crc.InitInternalTables();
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
			if (m_memoryStream != null)
			{
				m_memoryStream.Dispose();
				m_memoryStream = null;
			}
			if (m_binaryWriter != null)
			{
				m_binaryWriter.Dispose();
				m_binaryWriter = null;
			}
			if (m_PageImpressionTable != null)
			{
				m_PageImpressionTable.Dispose();
				m_PageImpressionTable = null;
			}
			if (m_PageImpressionQueryRuleTable != null)
			{
				m_PageImpressionQueryRuleTable.Dispose();
				m_PageImpressionQueryRuleTable = null;
			}
			if (m_PageImpressionBlockTable != null)
			{
				m_PageImpressionBlockTable.Dispose();
				m_PageImpressionBlockTable = null;
			}
			if (m_PageImpressionResultTable != null)
			{
				m_PageImpressionResultTable.Dispose();
				m_PageImpressionResultTable = null;
			}
			if (m_ResultDocs != null)
			{
				m_ResultDocs.Dispose();
				m_ResultDocs = null;
			}
			if (m_ResultToDocMap != null)
			{
				m_ResultToDocMap.Dispose();
				m_ResultToDocMap = null;
			}
		}
		m_disposed = true;
	}

	private long GetPageImpressionId()
	{
		lock (m_idSync)
		{
			if (m_idsAllocated <= 0)
			{
				m_nextId = QueryLogUtility.AllocatePageImpressionIds(m_queryLogSettings.SearchServiceApplication, 1000L);
				m_idsAllocated = 1000;
			}
			m_idsAllocated--;
			return m_nextId++;
		}
	}

	public void AddPageImpression(QueryLogPageImpression pageImpression, PageImpressionInfo info)
	{
		int num;
		try
		{
			num = AddPageImpressionHelper(pageImpression, info);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(299105u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Could not Add Query Info to the queue:" + Logs.ExceptionInfo(ex));
			throw;
		}
		if ((MaxQueueLength != -1 && num >= MaxQueueLength) || MaxInsertDelayMilliseconds == 0)
		{
			FlushToDatabase();
		}
	}

	internal void FlushToDatabase()
	{
		m_queryLogSettings.Refresh();
		if (m_queryLogSettings.QLogEnabled && !m_queryLogSettings.LinksStoreRepartitioningInProgress)
		{
			FlushToDatabase(m_queryLogSettings, GetTable(ref m_PageImpressionTable, m_PageImpressionTableLock), "MSSQLogPageImpressionQuery", copyPartitionBucket: false);
			FlushToDatabase(m_queryLogSettings, GetTable(ref m_PageImpressionQueryRuleTable, m_PageImpressionQueryRuleTableLock), "MSSQLogPageImpressionQueryRule", copyPartitionBucket: true);
			FlushToDatabase(m_queryLogSettings, GetTable(ref m_PageImpressionBlockTable, m_PageImpressionBlockTableLock), "MSSQLogPageImpressionBlock", copyPartitionBucket: true);
			FlushToDatabase(m_queryLogSettings, GetTable(ref m_PageImpressionResultTable, m_PageImpressionResultTableLock), "MSSQLogPageImpressionResult", copyPartitionBucket: true);
			FlushToDatabase(m_queryLogSettings, GetTable(ref m_ResultDocs, m_ResultDocsLock), "MSSQLogResultDocsUnprocessed", copyPartitionBucket: false);
			FlushToDatabase(m_queryLogSettings, GetTable(ref m_ResultToDocMap, m_ResultToDocMapLock), "MSSQLogPageImpressionResultUnprocessed", copyPartitionBucket: true);
		}
		else
		{
			GetTable(ref m_PageImpressionTable, m_PageImpressionTableLock);
			GetTable(ref m_PageImpressionQueryRuleTable, m_PageImpressionQueryRuleTableLock);
			GetTable(ref m_PageImpressionBlockTable, m_PageImpressionBlockTableLock);
			GetTable(ref m_PageImpressionResultTable, m_PageImpressionResultTableLock);
			GetTable(ref m_ResultDocs, m_ResultDocsLock);
			GetTable(ref m_ResultToDocMap, m_ResultToDocMapLock);
		}
	}

	internal static void FlushToDatabase(QueryLogSettings queryLogSettings, DataTable logTable, string destTableName, bool copyPartitionBucket)
	{
		if (queryLogSettings.LinksStoreRepartitioningInProgress)
		{
			ULS.SendTraceTag(1626248u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "PageImpressionQueue: Query logging is paused for refactoring. Do not flush table {0}.", destTableName);
			return;
		}
		ULS.SendTraceTag(897413u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "PageImpressionQueue: Flushing table {0}.", destTableName);
		if (logTable == null)
		{
			throw new ArgumentNullException("logTable");
		}
		List<SqlBulkCopyColumnMapping> list = new List<SqlBulkCopyColumnMapping>();
		foreach (DataColumn column in logTable.Columns)
		{
			if (!string.Equals(column.ColumnName, "internalLinksDB", StringComparison.OrdinalIgnoreCase) && (copyPartitionBucket || !string.Equals(column.ColumnName, "partitionBucket", StringComparison.OrdinalIgnoreCase)))
			{
				list.Add(new SqlBulkCopyColumnMapping(column.ColumnName, column.ColumnName));
			}
		}
		DataColumn dataColumn2 = logTable.Columns["internalLinksDB"];
		DataColumn dataColumn3 = logTable.Columns["partitionBucket"];
		if (dataColumn2 != null && dataColumn3 != null)
		{
			int ordinal = dataColumn2.Ordinal;
			int ordinal2 = dataColumn3.Ordinal;
			DataRowCollection rows = logTable.Rows;
			for (int i = 0; i < rows.Count; i++)
			{
				short partitionInd = (short)rows[i][ordinal2];
				Guid partition = queryLogSettings.GetPartition(partitionInd);
				rows[i][ordinal] = partition;
			}
		}
		SqlBulkCopyColumnMapping[] columnMappings = list.ToArray();
		SearchServiceApplication searchServiceApplication = queryLogSettings.SearchServiceApplication;
		foreach (LinksStore item in (IEnumerable<LinksStore>)searchServiceApplication.LinksStores)
		{
			Guid id = item.Id;
			for (int j = 0; j < 10; j++)
			{
				bool flag = false;
				try
				{
					if (logTable.Rows.Count > 0)
					{
						string filterExpression = string.Format(CultureInfo.InvariantCulture, "internalLinksDB = '{0}'", new object[1] { id });
						DataRow[] array = logTable.Select(filterExpression);
						if (array.Length > 0)
						{
							using TransactionalSqlSession transactionalSqlSession = TransactionalSqlSession.GetSession(((SPDatabase)item.Database).DatabaseConnectionString, allowCommit: true);
							transactionalSqlSession.ExecuteBulkCopy(array, destTableName, columnMappings, SqlBulkCopyOptions.KeepNulls, 60);
							transactionalSqlSession.Commit();
						}
					}
					flag = true;
				}
				catch (InvalidOperationException ex)
				{
					ULS.SendTraceTag(299106u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Could not flush query logging to database:" + Logs.ExceptionInfo((Exception)ex));
					Thread.Sleep(500);
				}
				catch (SqlException ex2)
				{
					ULS.SendTraceTag(299107u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Could not flush query logging to database:" + Logs.ExceptionInfo((Exception)ex2));
					if (ex2.Number != 1205 && ex2.Number != -2)
					{
						throw;
					}
					Thread.Sleep(500);
				}
				if (flag)
				{
					break;
				}
			}
		}
		logTable.Rows.Clear();
		ULS.SendTraceTag(299136u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Query logs are sent to database.");
	}

	private void WatchQueue()
	{
		while (true)
		{
			Thread.Sleep(MaxInsertDelayMilliseconds);
			try
			{
				if (QueueLength > 0)
				{
					FlushToDatabase();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(299137u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Query log queue failed to flush records to database: " + ex.Message);
			}
		}
	}

	private int AddPageImpressionHelper(QueryLogPageImpression pageImpression, PageImpressionInfo info)
	{
		long num = -1L;
		if (info != null && info.PageImpressionId >= 0)
		{
			num = info.PageImpressionId;
		}
		else
		{
			num = GetPageImpressionId();
			if (info != null)
			{
				info.PageImpressionId = num;
			}
		}
		short num2 = -1;
		if (info != null && info.PartitionBucket >= 0)
		{
			num2 = info.PartitionBucket;
		}
		else
		{
			num2 = QueryLogUtility.GetPartitionBucket(crc, pageImpression.QueryString, pageImpression.LCID);
			if (info != null)
			{
				info.PartitionBucket = num2;
			}
		}
		_ = pageImpression.SearchTime;
		int hash = QueryLogUtility.GetHash(crc, pageImpression.QueryString, pageImpression.LCID);
		lock (m_PageImpressionTableLock)
		{
			DataRow dataRow = m_PageImpressionTable.NewRow();
			dataRow[m_colPIT_InternalLinksDB] = Guid.Empty;
			dataRow[m_colPIT_PageImpressionId] = num;
			dataRow[m_colPIT_QueryHash] = hash;
			dataRow[m_colPIT_PartitionBucket] = num2;
			dataRow[m_colPIT_QueryString] = pageImpression.QueryString;
			dataRow[m_colPIT_SearchTime] = pageImpression.SearchTime;
			dataRow[m_colPIT_SiteGuid] = pageImpression.SiteGuid;
			dataRow[m_colPIT_WebGuid] = pageImpression.WebGuid;
			dataRow[m_colPIT_AdvancedSearch] = pageImpression.AdvancedSearch;
			dataRow[m_colPIT_SuggestedQuery] = pageImpression.SuggestedQuery;
			if (pageImpression.BasePageImpressionId == 0)
			{
				pageImpression.BasePageImpressionId = num;
			}
			dataRow[m_colPIT_BasePageImpressionId] = pageImpression.BasePageImpressionId;
			DataVerification.ThrowIfInvalidString(pageImpression.DidYouMean, "pageImpression.DidYouMean", StringRestrictions.MustNotBeTooLong, 256);
			if (!string.IsNullOrEmpty(pageImpression.DidYouMean))
			{
				dataRow[m_colPIT_DidYouMean] = pageImpression.DidYouMean;
			}
			dataRow[m_colPIT_Continued] = pageImpression.ContinuedSession;
			dataRow[m_colPIT_Lcid] = pageImpression.LCID;
			dataRow[m_colPIT_SessionId] = pageImpression.SessionId;
			DataVerification.ThrowIfInvalidString(pageImpression.UserName, "pageImpression.UserName", StringRestrictions.MustNotBeTooLong, 256);
			dataRow[m_colPIT_UserName] = pageImpression.UserName;
			dataRow[m_colPIT_TenantId] = pageImpression.TenantId;
			dataRow[m_colPIT_ClientType] = pageImpression.ClientType;
			dataRow[m_colPIT_OriginalSourceId] = pageImpression.OriginalSourceId;
			if (!string.IsNullOrEmpty(pageImpression.Refiners) && pageImpression.Refiners.Length > 0)
			{
				if (pageImpression.Refiners.Length < 256)
				{
					dataRow[m_colPIT_Refiners] = pageImpression.Refiners;
				}
				else
				{
					ULS.SendTraceTag(1980177u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "PageImpressionQueue: refiners are too long to save."));
				}
			}
			m_PageImpressionTable.Rows.Add(dataRow);
		}
		if (pageImpression.QueryRules != null)
		{
			Guid[] queryRules = pageImpression.QueryRules;
			foreach (Guid guid in queryRules)
			{
				lock (m_PageImpressionQueryRuleTableLock)
				{
					DataRow dataRow2 = m_PageImpressionQueryRuleTable.NewRow();
					dataRow2[m_colPIQR_InternalLinksDB] = Guid.Empty;
					dataRow2[m_colPIQR_PageImpressionId] = num;
					dataRow2[m_colPIQR_PartitionBucket] = num2;
					dataRow2[m_colPIQR_QueryRuleId] = guid;
					m_PageImpressionQueryRuleTable.Rows.Add(dataRow2);
				}
			}
		}
		foreach (QueryLogPageImpressionBlock block in pageImpression.Blocks)
		{
			lock (m_PageImpressionBlockTableLock)
			{
				DataRow dataRow3 = m_PageImpressionBlockTable.NewRow();
				dataRow3[m_colPIB_InternalLinksDB] = Guid.Empty;
				dataRow3[m_colPIB_PageImpressionId] = num;
				dataRow3[m_colPIB_PartitionBucket] = num2;
				dataRow3[m_colPIB_BlockSet] = block.BlockSet;
				dataRow3[m_colPIB_BlockType] = block.BlockType;
				dataRow3[m_colPIB_BlockId] = block.BlockId;
				dataRow3[m_colPIB_BlockPosition] = block.BlockPosition;
				dataRow3[m_colPIB_TotalResultsCount] = block.TotalResultsCount;
				dataRow3[m_colPIB_ResultsOrder] = (byte)block.ResultsOrder;
				dataRow3[m_colPIB_QueryConditionRuleType] = block.QueryConditionRuleType;
				dataRow3[m_colPIB_ExternalNovelOrDupe] = block.ExternalNovelOrDupe;
				m_PageImpressionBlockTable.Rows.Add(dataRow3);
			}
		}
		foreach (QueryLogPageImpressionResult result in pageImpression.Results)
		{
			int hash2 = QueryLogUtility.GetHash(crc, result.Url);
			int hash3 = QueryLogUtility.GetHash(crc, result.Title);
			short partitionBucket = QueryLogUtility.GetPartitionBucket(hash2);
			lock (m_PageImpressionResultTableLock)
			{
				try
				{
					Guid guid2 = Guid.NewGuid();
					DataRow dataRow4 = m_ResultDocs.NewRow();
					dataRow4[m_colRD_InternalLinksDB] = Guid.Empty;
					DataVerification.ThrowIfInvalidString(result.Url, "doc.Url", StringRestrictions.MustNotBeTooLong, 4000);
					dataRow4[m_colRD_Url] = result.Url;
					dataRow4[m_colRD_UrlHash] = hash2;
					dataRow4[m_colRD_PartitionBucket] = partitionBucket;
					if (!string.IsNullOrEmpty(result.Title) && result.Title.Length > 1500)
					{
						result.Title = result.Title.Substring(0, 1500);
					}
					dataRow4[m_colRD_Title] = result.Title;
					dataRow4[m_colRD_TitleHash] = hash3;
					dataRow4[m_colRD_QueryPartitionBucket] = num2;
					dataRow4[m_colRD_TmpSearchResultId] = guid2;
					dataRow4[m_colRD_LastReference] = pageImpression.SearchTime;
					dataRow4[m_colRD_TenantId] = pageImpression.TenantId;
					m_ResultDocs.Rows.Add(dataRow4);
					dataRow4 = m_ResultToDocMap.NewRow();
					dataRow4[m_colRTD_InternalLinksDB] = Guid.Empty;
					dataRow4[m_colRTD_TmpSearchResultId] = guid2;
					dataRow4[m_colRTD_PageImpressionId] = num;
					dataRow4[m_colRTD_PartitionBucket] = num2;
					dataRow4[m_colRTD_BlockType] = result.BlockType;
					dataRow4[m_colRTD_ResultPosition] = result.ResultPosition;
					dataRow4[m_colRTD_SubResultIndex] = result.SubResultIndex;
					m_ResultToDocMap.Rows.Add(dataRow4);
					dataRow4 = m_PageImpressionResultTable.NewRow();
					dataRow4[m_colPIR_InternalLinksDB] = Guid.Empty;
					dataRow4[m_colPIR_PageImpressionId] = num;
					dataRow4[m_colPIR_PartitionBucket] = num2;
					dataRow4[m_colPIR_BlockType] = result.BlockType;
					dataRow4[m_colPIR_ResultPosition] = result.ResultPosition;
					dataRow4[m_colPIR_SubResultIndex] = result.SubResultIndex;
					dataRow4[m_colPIR_Score] = result.Score;
					dataRow4[m_colPIR_DocPartitionBucketId] = partitionBucket;
					if (result.ResultTypes != null)
					{
						dataRow4[m_colPIR_ResultTypes] = ConvertResultTypesToBinary(result.ResultTypes);
					}
					m_PageImpressionResultTable.Rows.Add(dataRow4);
				}
				catch (ArgumentOutOfRangeException)
				{
				}
			}
		}
		return m_PageImpressionTable.Rows.Count;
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

	internal CrcComputation QueryLogCRCComputation()
	{
		return crc;
	}
}
