using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BC9 RID: 11209
	internal abstract class SPXEventQueryCollector
	{
		// Token: 0x17008A1C RID: 35356
		// (get) Token: 0x0601B195 RID: 110997 RVA: 0x00953343 File Offset: 0x00951543
		// (set) Token: 0x0601B196 RID: 110998 RVA: 0x0095334B File Offset: 0x0095154B
		public IDictionary<int, Guid> SessionAttachIds { get; set; }

		// Token: 0x17008A1D RID: 35357
		// (get) Token: 0x0601B197 RID: 110999 RVA: 0x00953354 File Offset: 0x00951554
		public ICollection<SPXEventQueryCollector.QueryData> Queries
		{
			get
			{
				return this.m_Queries;
			}
		}

		// Token: 0x17008A1E RID: 35358
		// (get) Token: 0x0601B198 RID: 111000 RVA: 0x0095335C File Offset: 0x0095155C
		public SPXEventQueryCollector.ExecutionPlanThrottlingCache PlanThrottlingCache
		{
			get
			{
				return this.m_PlanThrottlingCache;
			}
		}

		// Token: 0x17008A1F RID: 35359
		// (get) Token: 0x0601B199 RID: 111001 RVA: 0x00953364 File Offset: 0x00951564
		public FileSystemCache PlanHandleCache
		{
			get
			{
				return this.m_PlanHandleCache;
			}
		}

		// Token: 0x17008A20 RID: 35360
		// (get) Token: 0x0601B19A RID: 111002 RVA: 0x0095336C File Offset: 0x0095156C
		// (set) Token: 0x0601B19B RID: 111003 RVA: 0x00953374 File Offset: 0x00951574
		internal Version SqlServerVersion { get; set; }

		// Token: 0x0601B19C RID: 111004 RVA: 0x00953380 File Offset: 0x00951580
		public SPXEventQueryCollector(string sessionName, string connString, Version sqlServerVersion)
		{
			this.SqlServerVersion = sqlServerVersion;
			this.CreateSessions(sessionName, connString);
		}

		// Token: 0x0601B19D RID: 111005 RVA: 0x00953418 File Offset: 0x00951618
		public static SPXEventQueryCollector CreateQueryCollector<T>(string sessionName, string connString)
		{
			SPXEventQueryCollector spxeventQueryCollector;
			using (SqlConnection sqlConnection = new SqlConnection(connString))
			{
				sqlConnection.Open();
				Version version = new Version(sqlConnection.ServerVersion);
				if (version.Major >= 11)
				{
					object[] array = new object[] { sessionName, connString, version };
					spxeventQueryCollector = (SPXEventQueryCollector)Activator.CreateInstance(typeof(T), array);
				}
				else
				{
					spxeventQueryCollector = new SPPreDenaliXEventQueryCollector(sessionName, connString, version);
				}
			}
			return spxeventQueryCollector;
		}

		// Token: 0x0601B19E RID: 111006 RVA: 0x009534A0 File Offset: 0x009516A0
		public void Start()
		{
			foreach (XEventsSession xeventsSession in this.m_Sessions)
			{
				if (!xeventsSession.HasStarted)
				{
					xeventsSession.Start();
				}
			}
		}

		// Token: 0x0601B19F RID: 111007 RVA: 0x009534D4 File Offset: 0x009516D4
		public void Stop()
		{
			foreach (XEventsSession xeventsSession in this.m_Sessions)
			{
				if (xeventsSession.HasStarted)
				{
					xeventsSession.Stop();
				}
			}
		}

		// Token: 0x0601B1A0 RID: 111008 RVA: 0x00953508 File Offset: 0x00951708
		public void ProcessData()
		{
			if (this.m_Sessions[this.m_CurrentSession].HasStarted)
			{
				this.m_Sessions[this.m_CurrentSession].ProcessData();
				this.m_CurrentSession = (this.m_CurrentSession + 1) % 2;
				this.m_lastBatchTimeUtc = this.m_lastEventTimeUtc;
			}
		}

		// Token: 0x0601B1A1 RID: 111009 RVA: 0x00953557 File Offset: 0x00951757
		public void Clear()
		{
			this.Queries.Clear();
			this.PlanThrottlingCache.RetireEntries();
		}

		// Token: 0x0601B1A2 RID: 111010
		protected abstract void RegisterEvents();

		// Token: 0x0601B1A3 RID: 111011 RVA: 0x00953570 File Offset: 0x00951770
		protected void CreateSessions(string sessionName, string connString)
		{
			sessionName = sessionName.Replace(' ', '_');
			this.m_Sessions = new XEventsSession[2];
			this.m_Sessions[0] = new XEventsSession(sessionName + "_0", connString, this.SqlServerVersion);
			this.m_Sessions[1] = new XEventsSession(sessionName + "_1", connString, this.SqlServerVersion);
			this.SessionAttachIds = new Dictionary<int, Guid>();
		}

		// Token: 0x0601B1A4 RID: 111012 RVA: 0x009535E0 File Offset: 0x009517E0
		protected void FinishProcessingQuery(Guid attachId)
		{
			SPXEventQueryCollector.QueryData queryData;
			if (this.m_InProcessingQueries.TryGetValue(attachId, out queryData))
			{
				ULS.SendTraceTag(1079260U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Finish query: attache Id {0}, SqlText: {1}", new object[] { attachId, queryData.Text });
				this.m_InProcessingQueries.Remove(attachId);
				if (!this.m_ProcessedQueries.ContainsKey(attachId))
				{
					this.AddToProcessedQueries(attachId);
					if (queryData.ExtendedEvents.Count > 1 && queryData.ExtendedEvents[queryData.ExtendedEvents.Count - 1] is RpcCompleted && queryData.Text == "Unable to retrieve SQL text")
					{
						ModuleEnd moduleEnd = queryData.ExtendedEvents[queryData.ExtendedEvents.Count - 2] as ModuleEnd;
						if (moduleEnd != null)
						{
							queryData.Procedure = moduleEnd.ObjectName;
						}
					}
					if (string.IsNullOrEmpty(queryData.Procedure))
					{
						queryData.Procedure = "RawSqlText";
					}
					this.CreateCompletePlan(queryData);
					this.Queries.Add(queryData);
				}
			}
		}

		// Token: 0x0601B1A5 RID: 111013 RVA: 0x009536EC File Offset: 0x009518EC
		protected void AddToProcessedQueries(Guid id)
		{
			if (this.m_ProcessedQueries.Count > 10000)
			{
				Dictionary<Guid, DateTime> dictionary = new Dictionary<Guid, DateTime>();
				DateTime utcNow = DateTime.UtcNow;
				foreach (KeyValuePair<Guid, DateTime> keyValuePair in this.m_ProcessedQueries)
				{
					if (keyValuePair.Value.AddMinutes(1.0) > utcNow)
					{
						dictionary.Add(keyValuePair.Key, keyValuePair.Value);
					}
				}
				this.m_ProcessedQueries = dictionary;
			}
			this.m_ProcessedQueries[id] = DateTime.UtcNow;
		}

		// Token: 0x0601B1A6 RID: 111014 RVA: 0x009537A4 File Offset: 0x009519A4
		protected void CheckSessionId(SqlExtendedEvent evt)
		{
			int num;
			if (int.TryParse(evt.GetAction(XEventActions.sqlserver_session_id) as string, out num))
			{
				Guid empty = Guid.Empty;
				if (this.SessionAttachIds.TryGetValue(num, out empty) && empty != evt.AttachId)
				{
					this.FinishProcessingQuery(empty);
				}
				this.SessionAttachIds[num] = evt.AttachId;
			}
		}

		// Token: 0x0601B1A7 RID: 111015 RVA: 0x00953804 File Offset: 0x00951A04
		protected bool InBoundaryList(SqlExtendedEvent evt)
		{
			bool flag = false;
			foreach (SqlExtendedEvent sqlExtendedEvent in this.m_BoundaryEvents)
			{
				if (sqlExtendedEvent.AttachId == evt.AttachId && sqlExtendedEvent.GetType() == evt.GetType())
				{
					flag = true;
					break;
				}
			}
			return flag;
		}

		// Token: 0x0601B1A8 RID: 111016 RVA: 0x00953880 File Offset: 0x00951A80
		protected void ConstructBoundaryList(SqlExtendedEvent evt)
		{
			if (this.m_BoundaryEvents.Count > 0 && this.m_BoundaryEvents[0].TimeStampUtc < evt.TimeStampUtc)
			{
				this.m_BoundaryEvents.Clear();
			}
			this.m_BoundaryEvents.Add(evt);
			this.m_lastEventTimeUtc = evt.TimeStampUtc;
		}

		// Token: 0x0601B1A9 RID: 111017 RVA: 0x009538DC File Offset: 0x00951ADC
		protected void ExtractInfoFromEvent(SqlExtendedEvent evt, out Guid correlationId, out long scopeId)
		{
			correlationId = Guid.Empty;
			scopeId = 0L;
			string text = evt.GetAction(XEventActions.sqlserver_client_app_name) as string;
			if (text != null && text.StartsWith("SharePoint Diagnostics:", StringComparison.Ordinal))
			{
				int length = "SharePoint Diagnostics:".Length;
				int num = length + 37;
				Guid.TryParse(text.Substring(length, 36), out correlationId);
				long.TryParse(text.Substring(num), out scopeId);
			}
		}

		// Token: 0x0601B1AA RID: 111018 RVA: 0x00953948 File Offset: 0x00951B48
		protected SPXEventQueryCollector.QueryData AppendSqlEventToQuery(SqlExtendedEvent evt)
		{
			SPXEventQueryCollector.QueryData queryData;
			if (!this.m_InProcessingQueries.ContainsKey(evt.AttachId))
			{
				queryData = new SPXEventQueryCollector.QueryData();
				this.m_InProcessingQueries[evt.AttachId] = queryData;
			}
			else
			{
				queryData = this.m_InProcessingQueries[evt.AttachId];
			}
			queryData.ExtendedEvents.Add(evt);
			return queryData;
		}

		// Token: 0x0601B1AB RID: 111019 RVA: 0x009539A4 File Offset: 0x00951BA4
		protected void CreateCompletePlan(SPXEventQueryCollector.QueryData query)
		{
			if (!this.PlanThrottlingCache.ShouldLogExecutionPlan(query))
			{
				return;
			}
			HashSet<string> hashSet = new HashSet<string>();
			List<string> list = new List<string>();
			foreach (string text in query.ExecutionPlanHandles)
			{
				if (!hashSet.Contains(text))
				{
					hashSet.Add(text);
					list.Add(text);
				}
			}
			IList<string> executionPlans = this.GetExecutionPlans(list);
			query.CompleteExecutionPlan = SPXEventQueryCollector.CombinePlans(executionPlans);
			this.PlanThrottlingCache.AddLoggedExecutionPlan(query);
		}

		// Token: 0x0601B1AC RID: 111020 RVA: 0x00953A44 File Offset: 0x00951C44
		protected static string CombinePlans(IList<string> plans)
		{
			StringBuilder stringBuilder = new StringBuilder(4096);
			stringBuilder.Append("<ShowPlanXML xmlns=\"http://schemas.microsoft.com/sqlserver/2004/07/showplan\"><BatchSequence>");
			foreach (string text in plans)
			{
				if (!string.IsNullOrEmpty(text))
				{
					int num = text.IndexOf("<BatchSequence>", StringComparison.OrdinalIgnoreCase);
					int num2 = text.IndexOf("</BatchSequence>", StringComparison.OrdinalIgnoreCase);
					if (num > 0 && num2 > 0 && num < num2)
					{
						int i = num + 15;
						while (i < num2)
						{
							if (num2 - i < 40000)
							{
								stringBuilder.Append(text.Substring(i, num2 - i));
								i = num2;
							}
							else
							{
								stringBuilder.Append(text.Substring(i, 40000));
								i += 40000;
							}
						}
					}
				}
			}
			stringBuilder.Append("</BatchSequence></ShowPlanXML>");
			return stringBuilder.ToString();
		}

		// Token: 0x0601B1AD RID: 111021 RVA: 0x00953B38 File Offset: 0x00951D38
		protected IList<string> GetExecutionPlans(IList<string> hexHandles)
		{
			string[] array = new string[hexHandles.Count];
			StringBuilder stringBuilder = new StringBuilder(256);
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				for (int i = 0; i < hexHandles.Count; i++)
				{
					string text;
					if (this.PlanHandleCache.TryGet(hexHandles[i], out text))
					{
						array[i] = text;
					}
					else
					{
						string text2 = string.Format(CultureInfo.InvariantCulture, "@plan{0}", new object[] { i });
						stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "SELECT query_plan,{0} FROM   sys.dm_exec_text_query_plan({1},0,-1);", new object[] { i, text2 }));
						sqlCommand.Parameters.Add(new SqlParameter(text2, SqlDbType.VarBinary, 64)).Value = SPXEventQueryCollector.HexStringToBytes(hexHandles[i]);
					}
				}
				sqlCommand.CommandText = stringBuilder.ToString();
				if (!string.IsNullOrEmpty(sqlCommand.CommandText))
				{
					using (SqlDataReader sqlDataReader = this.m_Sessions[this.m_CurrentSession].SqlSession.ExecuteReader(sqlCommand))
					{
						do
						{
							if (sqlDataReader.Read())
							{
								string text3 = (sqlDataReader.IsDBNull(0) ? string.Empty : sqlDataReader.GetString(0));
								int @int = sqlDataReader.GetInt32(1);
								if (!string.IsNullOrEmpty(text3))
								{
									array[@int] = text3;
								}
								this.PlanHandleCache.TryAdd(hexHandles[@int], text3);
							}
						}
						while (sqlDataReader.NextResult());
					}
					sqlCommand.Connection.Close();
				}
			}
			return array;
		}

		// Token: 0x0601B1AE RID: 111022 RVA: 0x00953D00 File Offset: 0x00951F00
		protected static string ExtractPlanHandleString(string xmlHandle)
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(xmlHandle) && xmlHandle.StartsWith("<plan handle='", StringComparison.OrdinalIgnoreCase))
			{
				int num = xmlHandle.IndexOf("'/", StringComparison.OrdinalIgnoreCase) - 1;
				if (num > 0)
				{
					text = xmlHandle.Substring("<plan handle='".Length, num - "<plan handle=".Length);
				}
			}
			return text;
		}

		// Token: 0x0601B1AF RID: 111023 RVA: 0x00953D5C File Offset: 0x00951F5C
		protected static void AppendExecutionPlan(SPXEventQueryCollector.QueryData query, SqlExtendedEvent evt)
		{
			string text = evt.GetAction(XEventActions.sqlserver_plan_handle) as string;
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = SPXEventQueryCollector.ExtractPlanHandleString(text);
				if (!string.IsNullOrEmpty(text2))
				{
					query.ExecutionPlanHandles.Add(SPXEventQueryCollector.ExtractPlanHandleString(text));
				}
			}
		}

		// Token: 0x0601B1B0 RID: 111024 RVA: 0x00953DA0 File Offset: 0x00951FA0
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

		// Token: 0x04011DFC RID: 73212
		internal const string RawSqlText = "RawSqlText";

		// Token: 0x04011DFD RID: 73213
		protected XEventsSession[] m_Sessions;

		// Token: 0x04011DFE RID: 73214
		protected int m_CurrentSession;

		// Token: 0x04011DFF RID: 73215
		protected DateTime m_lastEventTimeUtc = DateTime.MinValue.ToUniversalTime();

		// Token: 0x04011E00 RID: 73216
		protected DateTime m_lastBatchTimeUtc = DateTime.MinValue.ToUniversalTime();

		// Token: 0x04011E01 RID: 73217
		protected List<SqlExtendedEvent> m_BoundaryEvents = new List<SqlExtendedEvent>();

		// Token: 0x04011E02 RID: 73218
		protected Dictionary<Guid, SPXEventQueryCollector.QueryData> m_InProcessingQueries = new Dictionary<Guid, SPXEventQueryCollector.QueryData>();

		// Token: 0x04011E03 RID: 73219
		protected Dictionary<Guid, DateTime> m_ProcessedQueries = new Dictionary<Guid, DateTime>();

		// Token: 0x04011E04 RID: 73220
		protected IList<SPXEventQueryCollector.QueryData> m_Queries = new List<SPXEventQueryCollector.QueryData>();

		// Token: 0x04011E05 RID: 73221
		protected SPXEventQueryCollector.ExecutionPlanThrottlingCache m_PlanThrottlingCache = new SPXEventQueryCollector.ExecutionPlanThrottlingCache();

		// Token: 0x04011E06 RID: 73222
		protected FileSystemCache m_PlanHandleCache = new FileSystemCache("DiagnosticsPlanCache", 104857600L);

		// Token: 0x02002BCA RID: 11210
		public class QueryData
		{
			// Token: 0x17008A21 RID: 35361
			// (get) Token: 0x0601B1B1 RID: 111025 RVA: 0x00953DE6 File Offset: 0x00951FE6
			// (set) Token: 0x0601B1B2 RID: 111026 RVA: 0x00953DEE File Offset: 0x00951FEE
			public IList<SqlExtendedEvent> ExtendedEvents { get; private set; }

			// Token: 0x17008A22 RID: 35362
			// (get) Token: 0x0601B1B3 RID: 111027 RVA: 0x00953DF7 File Offset: 0x00951FF7
			// (set) Token: 0x0601B1B4 RID: 111028 RVA: 0x00953DFF File Offset: 0x00951FFF
			internal ulong PhysicalWrites { get; set; }

			// Token: 0x17008A23 RID: 35363
			// (get) Token: 0x0601B1B5 RID: 111029 RVA: 0x00953E08 File Offset: 0x00952008
			// (set) Token: 0x0601B1B6 RID: 111030 RVA: 0x00953E10 File Offset: 0x00952010
			internal ulong XEventLogicReads { get; set; }

			// Token: 0x17008A24 RID: 35364
			// (get) Token: 0x0601B1B7 RID: 111031 RVA: 0x00953E19 File Offset: 0x00952019
			// (set) Token: 0x0601B1B8 RID: 111032 RVA: 0x00953E21 File Offset: 0x00952021
			internal ulong CPU { get; set; }

			// Token: 0x17008A25 RID: 35365
			// (get) Token: 0x0601B1B9 RID: 111033 RVA: 0x00953E2A File Offset: 0x0095202A
			// (set) Token: 0x0601B1BA RID: 111034 RVA: 0x00953E32 File Offset: 0x00952032
			internal IList<string> ExecutionPlanHandles { get; set; }

			// Token: 0x17008A26 RID: 35366
			// (get) Token: 0x0601B1BB RID: 111035 RVA: 0x00953E3B File Offset: 0x0095203B
			// (set) Token: 0x0601B1BC RID: 111036 RVA: 0x00953E43 File Offset: 0x00952043
			public string CompleteExecutionPlan { get; set; }

			// Token: 0x17008A27 RID: 35367
			// (get) Token: 0x0601B1BD RID: 111037 RVA: 0x00953E4C File Offset: 0x0095204C
			// (set) Token: 0x0601B1BE RID: 111038 RVA: 0x00953E54 File Offset: 0x00952054
			public string Text { get; set; }

			// Token: 0x17008A28 RID: 35368
			// (get) Token: 0x0601B1BF RID: 111039 RVA: 0x00953E5D File Offset: 0x0095205D
			// (set) Token: 0x0601B1C0 RID: 111040 RVA: 0x00953E65 File Offset: 0x00952065
			public string Procedure { get; set; }

			// Token: 0x17008A29 RID: 35369
			// (get) Token: 0x0601B1C1 RID: 111041 RVA: 0x00953E6E File Offset: 0x0095206E
			// (set) Token: 0x0601B1C2 RID: 111042 RVA: 0x00953E76 File Offset: 0x00952076
			public Guid CorrelationId { get; set; }

			// Token: 0x17008A2A RID: 35370
			// (get) Token: 0x0601B1C3 RID: 111043 RVA: 0x00953E7F File Offset: 0x0095207F
			// (set) Token: 0x0601B1C4 RID: 111044 RVA: 0x00953E87 File Offset: 0x00952087
			public long ScopeId { get; set; }

			// Token: 0x17008A2B RID: 35371
			// (get) Token: 0x0601B1C5 RID: 111045 RVA: 0x00953E90 File Offset: 0x00952090
			// (set) Token: 0x0601B1C6 RID: 111046 RVA: 0x00953E98 File Offset: 0x00952098
			public long Duration { get; set; }

			// Token: 0x17008A2C RID: 35372
			// (get) Token: 0x0601B1C7 RID: 111047 RVA: 0x00953EA1 File Offset: 0x009520A1
			// (set) Token: 0x0601B1C8 RID: 111048 RVA: 0x00953EA9 File Offset: 0x009520A9
			public string ApplicationName { get; set; }

			// Token: 0x17008A2D RID: 35373
			// (get) Token: 0x0601B1C9 RID: 111049 RVA: 0x00953EB2 File Offset: 0x009520B2
			// (set) Token: 0x0601B1CA RID: 111050 RVA: 0x00953EBA File Offset: 0x009520BA
			public DateTime StartTime { get; set; }

			// Token: 0x17008A2E RID: 35374
			// (get) Token: 0x0601B1CB RID: 111051 RVA: 0x00953EC3 File Offset: 0x009520C3
			// (set) Token: 0x0601B1CC RID: 111052 RVA: 0x00953ECB File Offset: 0x009520CB
			public DateTime EndTime { get; set; }

			// Token: 0x17008A2F RID: 35375
			// (get) Token: 0x0601B1CD RID: 111053 RVA: 0x00953ED4 File Offset: 0x009520D4
			// (set) Token: 0x0601B1CE RID: 111054 RVA: 0x00953EDC File Offset: 0x009520DC
			public string clientHostName { get; set; }

			// Token: 0x17008A30 RID: 35376
			// (get) Token: 0x0601B1CF RID: 111055 RVA: 0x00953EE5 File Offset: 0x009520E5
			// (set) Token: 0x0601B1D0 RID: 111056 RVA: 0x00953EED File Offset: 0x009520ED
			public int clientProcessID { get; set; }

			// Token: 0x17008A31 RID: 35377
			// (get) Token: 0x0601B1D1 RID: 111057 RVA: 0x00953EF6 File Offset: 0x009520F6
			// (set) Token: 0x0601B1D2 RID: 111058 RVA: 0x00953EFE File Offset: 0x009520FE
			public int spid { get; set; }

			// Token: 0x17008A32 RID: 35378
			// (get) Token: 0x0601B1D3 RID: 111059 RVA: 0x00953F07 File Offset: 0x00952107
			// (set) Token: 0x0601B1D4 RID: 111060 RVA: 0x00953F0F File Offset: 0x0095210F
			public string sqlSecurityLoginName { get; set; }

			// Token: 0x17008A33 RID: 35379
			// (get) Token: 0x0601B1D5 RID: 111061 RVA: 0x00953F18 File Offset: 0x00952118
			// (set) Token: 0x0601B1D6 RID: 111062 RVA: 0x00953F20 File Offset: 0x00952120
			public string DatabaseName { get; set; }

			// Token: 0x17008A34 RID: 35380
			// (get) Token: 0x0601B1D7 RID: 111063 RVA: 0x00953F29 File Offset: 0x00952129
			// (set) Token: 0x0601B1D8 RID: 111064 RVA: 0x00953F31 File Offset: 0x00952131
			public string ServerName { get; set; }

			// Token: 0x0601B1D9 RID: 111065 RVA: 0x00953F3A File Offset: 0x0095213A
			public QueryData()
			{
				this.ExecutionPlanHandles = new List<string>();
				this.ExtendedEvents = new List<SqlExtendedEvent>();
			}

			// Token: 0x0601B1DA RID: 111066 RVA: 0x00953F58 File Offset: 0x00952158
			public IList<SPDiagnosticsData> BuildSPDiagnosticsData()
			{
				List<SPDiagnosticsData> list = new List<SPDiagnosticsData>();
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				if (!string.IsNullOrEmpty(this.CompleteExecutionPlan))
				{
					dictionary.Add(DiagnosticsDataNamespaceFactory.GetSqlLQueryExecutionPlan(this.Procedure), SPDiagnosticDataStore.CompressStringToBinary(this.CompleteExecutionPlan));
				}
				dictionary.Add(DiagnosticsDataNamespaceFactory.GetSqlLQueryPhysicalWrites(this.Procedure), this.PhysicalWrites);
				dictionary.Add(DiagnosticsDataNamespaceFactory.GetSqlLQuerySqlCPU(this.Procedure), this.CPU);
				dictionary.Add(DiagnosticsDataNamespaceFactory.GetSqlLQuerySqlDuration(this.Procedure), this.Duration);
				foreach (KeyValuePair<string, object> keyValuePair in dictionary)
				{
					SPDiagnosticsData spdiagnosticsData = this.CreateSPDiagsticsData();
					spdiagnosticsData.Name = keyValuePair.Key;
					spdiagnosticsData.Value = keyValuePair.Value;
					list.Add(spdiagnosticsData);
				}
				return list;
			}

			// Token: 0x0601B1DB RID: 111067 RVA: 0x00954054 File Offset: 0x00952254
			public SqlTraceEvent BuildSPTraceEvent()
			{
				SqlTraceEvent sqlTraceEvent = new SqlTraceEvent();
				sqlTraceEvent.serverName = this.ServerName;
				sqlTraceEvent.databaseName = this.DatabaseName;
				sqlTraceEvent.databaseID = 0;
				sqlTraceEvent.objectName = this.Procedure;
				sqlTraceEvent.startTime = this.StartTime;
				sqlTraceEvent.endTime = this.EndTime;
				sqlTraceEvent.duration = this.Duration;
				sqlTraceEvent.reads = (long)this.XEventLogicReads;
				sqlTraceEvent.writes = (long)this.PhysicalWrites;
				sqlTraceEvent.cpu = (int)((this.CPU > 2147483647UL) ? 2147483647UL : this.CPU);
				sqlTraceEvent.textData = this.Text ?? string.Empty;
				sqlTraceEvent.binaryData = null;
				sqlTraceEvent.ntUserName = "";
				sqlTraceEvent.clientHostName = this.clientHostName ?? string.Empty;
				sqlTraceEvent.clientProcessID = this.clientProcessID;
				sqlTraceEvent.applicationName = this.ApplicationName ?? string.Empty;
				sqlTraceEvent.sqlSecurityLoginName = this.sqlSecurityLoginName ?? string.Empty;
				sqlTraceEvent.spid = this.spid;
				if (sqlTraceEvent.endTime < new DateTime(2000, 1, 1))
				{
					sqlTraceEvent.endTime = sqlTraceEvent.startTime;
				}
				return sqlTraceEvent;
			}

			// Token: 0x0601B1DC RID: 111068 RVA: 0x00954198 File Offset: 0x00952398
			private SPDiagnosticsData CreateSPDiagsticsData()
			{
				return new SPDiagnosticsData
				{
					CorrelationId = this.CorrelationId,
					ScopeId = this.ScopeId,
					TimeStampUtc = DateTime.UtcNow
				};
			}
		}

		// Token: 0x02002BCB RID: 11211
		public class ExecutionPlanThrottlingCache
		{
			// Token: 0x0601B1DD RID: 111069 RVA: 0x009541D0 File Offset: 0x009523D0
			public bool ShouldLogExecutionPlan(SPXEventQueryCollector.QueryData query)
			{
				if (this.ExceedMaxQuota(query))
				{
					return false;
				}
				if (query.Procedure.Equals("RawSqlText", StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				string text = string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[] { query.CorrelationId, query.Procedure });
				return !this.m_SavedStoredProcedures.ContainsKey(text);
			}

			// Token: 0x0601B1DE RID: 111070 RVA: 0x0095423C File Offset: 0x0095243C
			public void AddLoggedExecutionPlan(SPXEventQueryCollector.QueryData query)
			{
				int num = 1;
				DateTime utcNow = DateTime.UtcNow;
				KeyValuePair<int, DateTime> keyValuePair;
				if (this.m_SavedCount.TryGetValue(query.CorrelationId, out keyValuePair))
				{
					num += keyValuePair.Key;
				}
				this.m_SavedCount[query.CorrelationId] = new KeyValuePair<int, DateTime>(num, utcNow);
				string text = string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[] { query.CorrelationId, query.Procedure });
				this.m_SavedStoredProcedures[text] = utcNow;
			}

			// Token: 0x0601B1DF RID: 111071 RVA: 0x009542C8 File Offset: 0x009524C8
			public void RetireEntries()
			{
				DateTime utcNow = DateTime.UtcNow;
				Dictionary<string, DateTime> dictionary = new Dictionary<string, DateTime>();
				foreach (KeyValuePair<string, DateTime> keyValuePair in this.m_SavedStoredProcedures)
				{
					if (keyValuePair.Value.AddMinutes(5.0) > utcNow)
					{
						dictionary.Add(keyValuePair.Key, keyValuePair.Value);
					}
				}
				this.m_SavedStoredProcedures = dictionary;
				Dictionary<Guid, KeyValuePair<int, DateTime>> dictionary2 = new Dictionary<Guid, KeyValuePair<int, DateTime>>();
				foreach (KeyValuePair<Guid, KeyValuePair<int, DateTime>> keyValuePair2 in this.m_SavedCount)
				{
					if (keyValuePair2.Value.Value.AddMinutes(5.0) > utcNow)
					{
						dictionary2.Add(keyValuePair2.Key, keyValuePair2.Value);
					}
				}
				this.m_SavedCount = dictionary2;
			}

			// Token: 0x0601B1E0 RID: 111072 RVA: 0x009543E8 File Offset: 0x009525E8
			private bool ExceedMaxQuota(SPXEventQueryCollector.QueryData query)
			{
				bool flag = false;
				KeyValuePair<int, DateTime> keyValuePair;
				if (this.m_SavedCount.TryGetValue(query.CorrelationId, out keyValuePair))
				{
					flag = keyValuePair.Key >= 25;
				}
				return flag;
			}

			// Token: 0x04011E1D RID: 73245
			private Dictionary<string, DateTime> m_SavedStoredProcedures = new Dictionary<string, DateTime>();

			// Token: 0x04011E1E RID: 73246
			private Dictionary<Guid, KeyValuePair<int, DateTime>> m_SavedCount = new Dictionary<Guid, KeyValuePair<int, DateTime>>();
		}
	}
}
