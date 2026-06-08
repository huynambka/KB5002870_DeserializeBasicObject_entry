using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer.WebService;

internal class AccessSessionState : IDisposable, IAttachedSessionObject
{
	private const int MaximumCachedResultSets = 10;

	private long m_startTick;

	private bool m_closePending;

	private bool? m_isNewImageStorageEnabled;

	private Dictionary<string, CachedResultSet> m_resultSetInfo;

	private Lazy<AccessObjectSchemaStore> m_objectSchemaStore;

	private IDictionary<string, int> m_approximateRowCounts;

	private List<string> m_dataSourceNames;

	internal bool IsNewImageStorageEnabled
	{
		get
		{
			if (!m_isNewImageStorageEnabled.HasValue)
			{
				m_isNewImageStorageEnabled = AccessServiceSoap.GetNewImageStorageState();
			}
			return m_isNewImageStorageEnabled.Value;
		}
	}

	internal Application CurrentApplication { get; set; }

	internal CurrentUser CurrentUser { get; set; }

	internal IDictionary<string, CachedResultSet> ResultSetInfo => m_resultSetInfo;

	internal AccessObjectSchemaStore ObjectSchemaStore
	{
		get
		{
			if (m_objectSchemaStore == null)
			{
				m_objectSchemaStore = new Lazy<AccessObjectSchemaStore>(() => new AccessObjectSchemaStore(CurrentApplication, CurrentUser), LazyThreadSafetyMode.ExecutionAndPublication);
			}
			return m_objectSchemaStore.Value;
		}
	}

	internal IDictionary<string, int> ApproximateRowCounts => m_approximateRowCounts;

	internal bool IsClosePending => m_closePending;

	internal TemplateState AsyncTemplateState { get; set; }

	internal AccessSessionState()
	{
		m_startTick = DateTime.Now.Ticks;
		ULS.PerfmonIncrement(PCID.AsAdsActiveSessions, 1L);
		m_resultSetInfo = new Dictionary<string, CachedResultSet>();
		m_dataSourceNames = new List<string>();
	}

	public void Dispose()
	{
		PerfmonUtilities.SetDurationTicks(PCID.AsAdsSessionTimeAvg, PCID.AsAdsSessionTimeAvgBase, m_startTick);
		ULS.PerfmonIncrement(PCID.AsAdsActiveSessions, -1L);
		ClearResultSet();
		if (m_objectSchemaStore != null)
		{
			m_objectSchemaStore.Value.Dispose();
			m_objectSchemaStore = null;
		}
	}

	public bool CanClose()
	{
		return true;
	}

	public void SetClosePending()
	{
		m_closePending = true;
	}

	public long ComputeUsedMemory()
	{
		long num = 0L;
		if (m_resultSetInfo == null)
		{
			return num;
		}
		foreach (CachedResultSet value in m_resultSetInfo.Values)
		{
			num += value.UsedMemory;
		}
		return num;
	}

	internal void ClearResultSet()
	{
		foreach (CachedResultSet value in m_resultSetInfo.Values)
		{
			ULS.SendTraceTag(303757u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "AccessSessionState.ClearResultSet: Disposing resultSet {0}.", value.Source);
			value.Dispose();
		}
		m_resultSetInfo.Clear();
	}

	internal void AddResultSet(CachedResultSet newResultSet, out string cacheId)
	{
		lock (ResultSetInfo)
		{
			cacheId = Guid.NewGuid().ToString();
			if (ResultSetInfo.Count == 10)
			{
				ULS.SendTraceTag(3006940u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessSessionState.AddResultSet: Maximum number of CachedResultSets reached. Removing the first one {0}.", ResultSetInfo.ElementAt(0).Key);
				ResultSetInfo.Remove(ResultSetInfo.ElementAt(0));
			}
			ResultSetInfo.Add(cacheId, newResultSet);
		}
		ULS.SendTraceTag(3006941u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "AccessSessionState.AddResultSet: Added a new CachedResultSet resultSet {0}.", cacheId);
	}

	internal void RemoveResultSet(string cacheId)
	{
		ULS.SendTraceTag(3006942u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AccessSessionState.RemoveResultSet: Removing CachedResultSet {0}.", cacheId);
		lock (ResultSetInfo)
		{
			if (!string.IsNullOrEmpty(cacheId) && ResultSetInfo.ContainsKey(cacheId))
			{
				CachedResultSet cachedResultSet = ResultSetInfo[cacheId];
				cachedResultSet.Dispose();
				ResultSetInfo.Remove(cacheId);
			}
		}
	}

	internal CachedResultSet GetResultSet(string cacheId)
	{
		if (cacheId == null)
		{
			throw new DataException(AccessServerMessageId.DataException_CacheOperationInvalid, cacheId);
		}
		ResultSetInfo.TryGetValue(cacheId, out var value);
		return value;
	}

	internal void SetApproximateRowCountsForAllTables()
	{
		m_approximateRowCounts = DataProviderRedirector.GetApproximateRowCountForAllTables(CurrentApplication, CurrentUser);
		m_dataSourceNames.Clear();
		m_dataSourceNames.AddRange(m_approximateRowCounts.Keys);
		m_dataSourceNames.RemoveAll(IsInvalidDataSource);
	}

	internal string[] GetDataSourceNames()
	{
		if (m_approximateRowCounts == null)
		{
			SetApproximateRowCountsForAllTables();
		}
		return m_dataSourceNames.ToArray();
	}

	private static bool IsInvalidDataSource(string dataSourceName)
	{
		if (!(dataSourceName == ApplicationDatabase.TraceTableName))
		{
			return IsEmbeddedQueryName(dataSourceName);
		}
		return true;
	}

	private static bool IsEmbeddedQueryName(string dataSourceName)
	{
		Guid result = Guid.Empty;
		return Guid.TryParseExact(dataSourceName, "D", out result);
	}
}
