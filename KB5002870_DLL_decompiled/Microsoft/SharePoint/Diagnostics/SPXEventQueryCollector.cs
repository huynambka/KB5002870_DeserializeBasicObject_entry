using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.Diagnostics;

internal abstract class SPXEventQueryCollector
{
	public class QueryData
	{
		public IList<SqlExtendedEvent> ExtendedEvents { get; private set; }

		internal ulong PhysicalWrites { get; set; }

		internal ulong XEventLogicReads { get; set; }

		internal ulong CPU { get; set; }

		internal IList<string> ExecutionPlanHandles { get; set; }

		public string CompleteExecutionPlan { get; set; }

		public string Text { get; set; }

		public string Procedure { get; set; }

		public Guid CorrelationId { get; set; }

		public long ScopeId { get; set; }

		public long Duration { get; set; }

		public string ApplicationName { get; set; }

		public DateTime StartTime { get; set; }

		public DateTime EndTime { get; set; }

		public string clientHostName { get; set; }

		public int clientProcessID { get; set; }

		public int spid { get; set; }

		public string sqlSecurityLoginName { get; set; }

		public string DatabaseName { get; set; }

		public string ServerName { get; set; }

		public QueryData()
		{
			ExecutionPlanHandles = new List<string>();
			ExtendedEvents = new List<SqlExtendedEvent>();
		}

		public IList<SPDiagnosticsData> BuildSPDiagnosticsData()
		{
			List<SPDiagnosticsData> list = new List<SPDiagnosticsData>();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (!string.IsNullOrEmpty(CompleteExecutionPlan))
			{
				dictionary.Add(DiagnosticsDataNamespaceFactory.GetSqlLQueryExecutionPlan(Procedure), SPDiagnosticDataStore.CompressStringToBinary(CompleteExecutionPlan));
			}
			dictionary.Add(DiagnosticsDataNamespaceFactory.GetSqlLQueryPhysicalWrites(Procedure), PhysicalWrites);
			dictionary.Add(DiagnosticsDataNamespaceFactory.GetSqlLQuerySqlCPU(Procedure), CPU);
			dictionary.Add(DiagnosticsDataNamespaceFactory.GetSqlLQuerySqlDuration(Procedure), Duration);
			foreach (KeyValuePair<string, object> item in dictionary)
			{
				SPDiagnosticsData sPDiagnosticsData = CreateSPDiagsticsData();
				sPDiagnosticsData.Name = item.Key;
				sPDiagnosticsData.Value = item.Value;
				list.Add(sPDiagnosticsData);
			}
			return list;
		}

		public SqlTraceEvent BuildSPTraceEvent()
		{
			SqlTraceEvent sqlTraceEvent = new SqlTraceEvent();
			sqlTraceEvent.serverName = ServerName;
			sqlTraceEvent.databaseName = DatabaseName;
			sqlTraceEvent.databaseID = 0;
			sqlTraceEvent.objectName = Procedure;
			sqlTraceEvent.startTime = StartTime;
			sqlTraceEvent.endTime = EndTime;
			sqlTraceEvent.duration = Duration;
			sqlTraceEvent.reads = (long)XEventLogicReads;
			sqlTraceEvent.writes = (long)PhysicalWrites;
			sqlTraceEvent.cpu = (int)((CPU > int.MaxValue) ? int.MaxValue : CPU);
			sqlTraceEvent.textData = Text ?? string.Empty;
			sqlTraceEvent.binaryData = null;
			sqlTraceEvent.ntUserName = "";
			sqlTraceEvent.clientHostName = clientHostName ?? string.Empty;
			sqlTraceEvent.clientProcessID = clientProcessID;
			sqlTraceEvent.applicationName = ApplicationName ?? string.Empty;
			sqlTraceEvent.sqlSecurityLoginName = sqlSecurityLoginName ?? string.Empty;
			sqlTraceEvent.spid = spid;
			if (sqlTraceEvent.endTime < new DateTime(2000, 1, 1))
			{
				sqlTraceEvent.endTime = sqlTraceEvent.startTime;
			}
			return sqlTraceEvent;
		}

		private SPDiagnosticsData CreateSPDiagsticsData()
		{
			SPDiagnosticsData sPDiagnosticsData = new SPDiagnosticsData();
			sPDiagnosticsData.CorrelationId = CorrelationId;
			sPDiagnosticsData.ScopeId = ScopeId;
			sPDiagnosticsData.TimeStampUtc = DateTime.UtcNow;
			return sPDiagnosticsData;
		}
	}

	public class ExecutionPlanThrottlingCache
	{
		private Dictionary<string, DateTime> m_SavedStoredProcedures = new Dictionary<string, DateTime>();

		private Dictionary<Guid, KeyValuePair<int, DateTime>> m_SavedCount = new Dictionary<Guid, KeyValuePair<int, DateTime>>();

		public bool ShouldLogExecutionPlan(QueryData query)
		{
			if (ExceedMaxQuota(query))
			{
				return false;
			}
			if (query.Procedure.Equals("RawSqlText", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			string key = string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { query.CorrelationId, query.Procedure });
			return !m_SavedStoredProcedures.ContainsKey(key);
		}

		public void AddLoggedExecutionPlan(QueryData query)
		{
			int num = 1;
			DateTime utcNow = DateTime.UtcNow;
			if (m_SavedCount.TryGetValue(query.CorrelationId, out var value))
			{
				num += value.Key;
			}
			m_SavedCount[query.CorrelationId] = new KeyValuePair<int, DateTime>(num, utcNow);
			string key = string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { query.CorrelationId, query.Procedure });
			m_SavedStoredProcedures[key] = utcNow;
		}

		public void RetireEntries()
		{
			DateTime utcNow = DateTime.UtcNow;
			Dictionary<string, DateTime> dictionary = new Dictionary<string, DateTime>();
			foreach (KeyValuePair<string, DateTime> savedStoredProcedure in m_SavedStoredProcedures)
			{
				if (savedStoredProcedure.Value.AddMinutes(5.0) > utcNow)
				{
					dictionary.Add(savedStoredProcedure.Key, savedStoredProcedure.Value);
				}
			}
			m_SavedStoredProcedures = dictionary;
			Dictionary<Guid, KeyValuePair<int, DateTime>> dictionary2 = new Dictionary<Guid, KeyValuePair<int, DateTime>>();
			foreach (KeyValuePair<Guid, KeyValuePair<int, DateTime>> item in m_SavedCount)
			{
				if (item.Value.Value.AddMinutes(5.0) > utcNow)
				{
					dictionary2.Add(item.Key, item.Value);
				}
			}
			m_SavedCount = dictionary2;
		}

		private bool ExceedMaxQuota(QueryData query)
		{
			bool result = false;
			if (m_SavedCount.TryGetValue(query.CorrelationId, out var value))
			{
				result = value.Key >= 25;
			}
			return result;
		}
	}

	internal const string RawSqlText = "RawSqlText";

	protected XEventsSession[] m_Sessions;

	protected int m_CurrentSession;

	protected DateTime m_lastEventTimeUtc = DateTime.MinValue.ToUniversalTime();

	protected DateTime m_lastBatchTimeUtc = DateTime.MinValue.ToUniversalTime();

	protected List<SqlExtendedEvent> m_BoundaryEvents = new List<SqlExtendedEvent>();

	protected Dictionary<Guid, QueryData> m_InProcessingQueries = new Dictionary<Guid, QueryData>();

	protected Dictionary<Guid, DateTime> m_ProcessedQueries = new Dictionary<Guid, DateTime>();

	protected IList<QueryData> m_Queries = new List<QueryData>();

	protected ExecutionPlanThrottlingCache m_PlanThrottlingCache = new ExecutionPlanThrottlingCache();

	protected FileSystemCache m_PlanHandleCache = new FileSystemCache("DiagnosticsPlanCache", 104857600L);

	public IDictionary<int, Guid> SessionAttachIds { get; set; }

	public ICollection<QueryData> Queries => m_Queries;

	public ExecutionPlanThrottlingCache PlanThrottlingCache => m_PlanThrottlingCache;

	public FileSystemCache PlanHandleCache => m_PlanHandleCache;

	internal Version SqlServerVersion { get; set; }

	public SPXEventQueryCollector(string sessionName, string connString, Version sqlServerVersion)
	{
		SqlServerVersion = sqlServerVersion;
		CreateSessions(sessionName, connString);
	}

	public static SPXEventQueryCollector CreateQueryCollector<T>(string sessionName, string connString)
	{
		using SqlConnection sqlConnection = new SqlConnection(connString);
		sqlConnection.Open();
		Version version = new Version(sqlConnection.ServerVersion);
		if (version.Major >= 11)
		{
			object[] args = new object[3] { sessionName, connString, version };
			return (SPXEventQueryCollector)Activator.CreateInstance(typeof(T), args);
		}
		return new SPPreDenaliXEventQueryCollector(sessionName, connString, version);
	}

	public void Start()
	{
		XEventsSession[] sessions = m_Sessions;
		foreach (XEventsSession xEventsSession in sessions)
		{
			if (!xEventsSession.HasStarted)
			{
				xEventsSession.Start();
			}
		}
	}

	public void Stop()
	{
		XEventsSession[] sessions = m_Sessions;
		foreach (XEventsSession xEventsSession in sessions)
		{
			if (xEventsSession.HasStarted)
			{
				xEventsSession.Stop();
			}
		}
	}

	public void ProcessData()
	{
		if (m_Sessions[m_CurrentSession].HasStarted)
		{
			m_Sessions[m_CurrentSession].ProcessData();
			m_CurrentSession = (m_CurrentSession + 1) % 2;
			m_lastBatchTimeUtc = m_lastEventTimeUtc;
		}
	}

	public void Clear()
	{
		Queries.Clear();
		PlanThrottlingCache.RetireEntries();
	}

	protected abstract void RegisterEvents();

	protected void CreateSessions(string sessionName, string connString)
	{
		sessionName = sessionName.Replace(' ', '_');
		m_Sessions = new XEventsSession[2];
		m_Sessions[0] = new XEventsSession(sessionName + "_0", connString, SqlServerVersion);
		m_Sessions[1] = new XEventsSession(sessionName + "_1", connString, SqlServerVersion);
		SessionAttachIds = new Dictionary<int, Guid>();
	}

	protected void FinishProcessingQuery(Guid attachId)
	{
		if (!m_InProcessingQueries.TryGetValue(attachId, out var value))
		{
			return;
		}
		ULS.SendTraceTag(1079260u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Finish query: attache Id {0}, SqlText: {1}", attachId, value.Text);
		m_InProcessingQueries.Remove(attachId);
		if (!m_ProcessedQueries.ContainsKey(attachId))
		{
			AddToProcessedQueries(attachId);
			if (value.ExtendedEvents.Count > 1 && value.ExtendedEvents[value.ExtendedEvents.Count - 1] is RpcCompleted && value.Text == "Unable to retrieve SQL text" && value.ExtendedEvents[value.ExtendedEvents.Count - 2] is ModuleEnd moduleEnd)
			{
				value.Procedure = moduleEnd.ObjectName;
			}
			if (string.IsNullOrEmpty(value.Procedure))
			{
				value.Procedure = "RawSqlText";
			}
			CreateCompletePlan(value);
			Queries.Add(value);
		}
	}

	protected void AddToProcessedQueries(Guid id)
	{
		if (m_ProcessedQueries.Count > 10000)
		{
			Dictionary<Guid, DateTime> dictionary = new Dictionary<Guid, DateTime>();
			DateTime utcNow = DateTime.UtcNow;
			foreach (KeyValuePair<Guid, DateTime> processedQuery in m_ProcessedQueries)
			{
				if (processedQuery.Value.AddMinutes(1.0) > utcNow)
				{
					dictionary.Add(processedQuery.Key, processedQuery.Value);
				}
			}
			m_ProcessedQueries = dictionary;
		}
		m_ProcessedQueries[id] = DateTime.UtcNow;
	}

	protected void CheckSessionId(SqlExtendedEvent evt)
	{
		if (int.TryParse(evt.GetAction(XEventActions.sqlserver_session_id) as string, out var result))
		{
			Guid value = Guid.Empty;
			if (SessionAttachIds.TryGetValue(result, out value) && value != evt.AttachId)
			{
				FinishProcessingQuery(value);
			}
			SessionAttachIds[result] = evt.AttachId;
		}
	}

	protected bool InBoundaryList(SqlExtendedEvent evt)
	{
		bool result = false;
		foreach (SqlExtendedEvent boundaryEvent in m_BoundaryEvents)
		{
			if (boundaryEvent.AttachId == evt.AttachId && boundaryEvent.GetType() == evt.GetType())
			{
				result = true;
				break;
			}
		}
		return result;
	}

	protected void ConstructBoundaryList(SqlExtendedEvent evt)
	{
		if (m_BoundaryEvents.Count > 0 && m_BoundaryEvents[0].TimeStampUtc < evt.TimeStampUtc)
		{
			m_BoundaryEvents.Clear();
		}
		m_BoundaryEvents.Add(evt);
		m_lastEventTimeUtc = evt.TimeStampUtc;
	}

	protected void ExtractInfoFromEvent(SqlExtendedEvent evt, out Guid correlationId, out long scopeId)
	{
		correlationId = Guid.Empty;
		scopeId = 0L;
		if (evt.GetAction(XEventActions.sqlserver_client_app_name) is string text && text.StartsWith("SharePoint Diagnostics:", StringComparison.Ordinal))
		{
			int length = "SharePoint Diagnostics:".Length;
			int startIndex = length + 37;
			Guid.TryParse(text.Substring(length, 36), out correlationId);
			long.TryParse(text.Substring(startIndex), out scopeId);
		}
	}

	protected QueryData AppendSqlEventToQuery(SqlExtendedEvent evt)
	{
		QueryData queryData = null;
		if (!m_InProcessingQueries.ContainsKey(evt.AttachId))
		{
			queryData = new QueryData();
			m_InProcessingQueries[evt.AttachId] = queryData;
		}
		else
		{
			queryData = m_InProcessingQueries[evt.AttachId];
		}
		queryData.ExtendedEvents.Add(evt);
		return queryData;
	}

	protected void CreateCompletePlan(QueryData query)
	{
		if (!PlanThrottlingCache.ShouldLogExecutionPlan(query))
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		List<string> list = new List<string>();
		foreach (string executionPlanHandle in query.ExecutionPlanHandles)
		{
			if (!hashSet.Contains(executionPlanHandle))
			{
				hashSet.Add(executionPlanHandle);
				list.Add(executionPlanHandle);
			}
		}
		IList<string> executionPlans = GetExecutionPlans(list);
		query.CompleteExecutionPlan = CombinePlans(executionPlans);
		PlanThrottlingCache.AddLoggedExecutionPlan(query);
	}

	protected static string CombinePlans(IList<string> plans)
	{
		StringBuilder stringBuilder = new StringBuilder(4096);
		stringBuilder.Append("<ShowPlanXML xmlns=\"http://schemas.microsoft.com/sqlserver/2004/07/showplan\"><BatchSequence>");
		foreach (string plan in plans)
		{
			if (string.IsNullOrEmpty(plan))
			{
				continue;
			}
			int num = plan.IndexOf("<BatchSequence>", StringComparison.OrdinalIgnoreCase);
			int num2 = plan.IndexOf("</BatchSequence>", StringComparison.OrdinalIgnoreCase);
			if (num <= 0 || num2 <= 0 || num >= num2)
			{
				continue;
			}
			int num3 = num + 15;
			while (num3 < num2)
			{
				if (num2 - num3 < 40000)
				{
					stringBuilder.Append(plan.Substring(num3, num2 - num3));
					num3 = num2;
				}
				else
				{
					stringBuilder.Append(plan.Substring(num3, 40000));
					num3 += 40000;
				}
			}
		}
		stringBuilder.Append("</BatchSequence></ShowPlanXML>");
		return stringBuilder.ToString();
	}

	protected IList<string> GetExecutionPlans(IList<string> hexHandles)
	{
		string[] array = new string[hexHandles.Count];
		StringBuilder stringBuilder = new StringBuilder(256);
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			for (int i = 0; i < hexHandles.Count; i++)
			{
				if (PlanHandleCache.TryGet(hexHandles[i], out var value))
				{
					array[i] = value;
					continue;
				}
				string text = string.Format(CultureInfo.InvariantCulture, "@plan{0}", new object[1] { i });
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "SELECT query_plan,{0} FROM   sys.dm_exec_text_query_plan({1},0,-1);", new object[2] { i, text }));
				sqlCommand.Parameters.Add(new SqlParameter(text, SqlDbType.VarBinary, 64)).Value = HexStringToBytes(hexHandles[i]);
			}
			sqlCommand.CommandText = stringBuilder.ToString();
			if (!string.IsNullOrEmpty(sqlCommand.CommandText))
			{
				using (SqlDataReader sqlDataReader = m_Sessions[m_CurrentSession].SqlSession.ExecuteReader(sqlCommand))
				{
					do
					{
						if (sqlDataReader.Read())
						{
							string text2 = (sqlDataReader.IsDBNull(0) ? string.Empty : sqlDataReader.GetString(0));
							int @int = sqlDataReader.GetInt32(1);
							if (!string.IsNullOrEmpty(text2))
							{
								array[@int] = text2;
							}
							PlanHandleCache.TryAdd(hexHandles[@int], text2);
						}
					}
					while (sqlDataReader.NextResult());
				}
				sqlCommand.Connection.Close();
			}
		}
		return array;
	}

	protected static string ExtractPlanHandleString(string xmlHandle)
	{
		string result = string.Empty;
		if (!string.IsNullOrEmpty(xmlHandle) && xmlHandle.StartsWith("<plan handle='", StringComparison.OrdinalIgnoreCase))
		{
			int num = xmlHandle.IndexOf("'/", StringComparison.OrdinalIgnoreCase) - 1;
			if (num > 0)
			{
				result = xmlHandle.Substring("<plan handle='".Length, num - "<plan handle=".Length);
			}
		}
		return result;
	}

	protected static void AppendExecutionPlan(QueryData query, SqlExtendedEvent evt)
	{
		string text = evt.GetAction(XEventActions.sqlserver_plan_handle) as string;
		if (!string.IsNullOrEmpty(text))
		{
			string value = ExtractPlanHandleString(text);
			if (!string.IsNullOrEmpty(value))
			{
				query.ExecutionPlanHandles.Add(ExtractPlanHandleString(text));
			}
		}
	}

	protected static byte[] HexStringToBytes(string hexString)
	{
		char[] array = hexString.ToCharArray();
		byte[] array2 = new byte[(array.Length - 2) / 2];
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i] = Convert.ToByte(new string(array, 2 + 2 * i, 2), 16);
		}
		return array2;
	}
}
