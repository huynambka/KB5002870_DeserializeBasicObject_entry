using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BD0 RID: 11216
	internal sealed class SPPreDenaliXEventQueryCollector : SPXEventQueryCollector
	{
		// Token: 0x0601B1F2 RID: 111090 RVA: 0x00954FA4 File Offset: 0x009531A4
		public SPPreDenaliXEventQueryCollector(string sessionName, string connString, Version sqlServerVersion)
			: base(sessionName, connString, sqlServerVersion)
		{
			this.RegisterEvents();
		}

		// Token: 0x0601B1F3 RID: 111091 RVA: 0x00954FB8 File Offset: 0x009531B8
		protected override void RegisterEvents()
		{
			List<SqlExtendedEvent> list = new List<SqlExtendedEvent>
			{
				new ModuleEnd(),
				new SqlStatementCompleted(),
				new RpcCompleted()
			};
			Guid empty = Guid.Empty;
			Guid guid = new Guid("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF");
			string text = string.Format(CultureInfo.InvariantCulture, "Where package0.Greater_than_equal_unicode_string(sqlserver.client_app_name,'SharePoint Diagnostics:{0}') \r\n                    AND package0.Less_than_equal_unicode_string(sqlserver.client_app_name,'SharePoint Diagnostics:{1}')", new object[] { empty, guid });
			foreach (SqlExtendedEvent sqlExtendedEvent in list)
			{
				sqlExtendedEvent.Predicate = text;
				sqlExtendedEvent.RegisteredActions.Add(XEventActions.sqlserver_client_app_name);
				sqlExtendedEvent.RegisteredActions.Add(XEventActions.sqlserver_plan_handle);
				sqlExtendedEvent.RegisteredActions.Add(XEventActions.sqlserver_sql_text);
				sqlExtendedEvent.RegisteredActions.Add(XEventActions.sqlserver_session_id);
			}
			foreach (XEventsSession xeventsSession in this.m_Sessions)
			{
				xeventsSession.RegisterEvent(list);
				xeventsSession.RegisterListener<SqlStatementCompleted>(new Action<SqlStatementCompleted>(this.OnSqlStatementCompleted));
				xeventsSession.RegisterListener<RpcCompleted>(new Action<RpcCompleted>(this.OnRpcCompleted));
				xeventsSession.RegisterListener<ModuleEnd>(new Action<ModuleEnd>(this.OnModuleEnd));
			}
		}

		// Token: 0x0601B1F4 RID: 111092 RVA: 0x00955114 File Offset: 0x00953314
		private void OnRpcCompleted(RpcCompleted evt)
		{
			ULS.SendTraceTag(1857120U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Get RpcComplete Event: Timestamp {0}, attache Id {1}", new object[] { evt.TimeStampUtc, evt.AttachId });
			if (evt.TimeStampUtc < this.m_lastBatchTimeUtc || (evt.TimeStampUtc == this.m_lastBatchTimeUtc && base.InBoundaryList(evt)))
			{
				return;
			}
			base.CheckSessionId(evt);
			base.ConstructBoundaryList(evt);
			SPXEventQueryCollector.QueryData queryData = base.AppendSqlEventToQuery(evt);
			queryData.CPU = evt.Cpu;
			queryData.PhysicalWrites = evt.Writes;
			queryData.Text = evt.GetAction(XEventActions.sqlserver_sql_text) as string;
			queryData.Duration = evt.Duration;
			queryData.EndTime = evt.TimeStampUtc;
			queryData.StartTime = evt.TimeStampUtc.AddMilliseconds((double)(queryData.Duration * -1L));
			queryData.XEventLogicReads = evt.Reads;
			queryData.ApplicationName = evt.GetAction(XEventActions.sqlserver_client_app_name) as string;
			queryData.clientHostName = evt.GetAction(XEventActions.sqlserver_client_hostname) as string;
			queryData.clientProcessID = (evt.GetAction(XEventActions.sqlserver_client_pid) as int?).GetValueOrDefault();
			queryData.sqlSecurityLoginName = evt.GetAction(XEventActions.sqlserver_username) as string;
			int num;
			if (int.TryParse(evt.GetAction(XEventActions.sqlserver_client_pid) as string, out num))
			{
				queryData.clientProcessID = num;
			}
			else
			{
				queryData.clientProcessID = 0;
			}
			int num2;
			if (int.TryParse(evt.GetAction(XEventActions.sqlserver_session_id) as string, out num2))
			{
				queryData.spid = num2;
			}
			else
			{
				queryData.spid = 0;
			}
			Guid guid;
			long num3;
			base.ExtractInfoFromEvent(evt, out guid, out num3);
			queryData.CorrelationId = guid;
			queryData.ScopeId = num3;
			SPXEventQueryCollector.AppendExecutionPlan(queryData, evt);
			base.FinishProcessingQuery(evt.AttachId);
		}

		// Token: 0x0601B1F5 RID: 111093 RVA: 0x009552E8 File Offset: 0x009534E8
		private void OnModuleEnd(ModuleEnd evt)
		{
			if (evt.TimeStampUtc < this.m_lastBatchTimeUtc || (evt.TimeStampUtc == this.m_lastBatchTimeUtc && base.InBoundaryList(evt)))
			{
				return;
			}
			base.CheckSessionId(evt);
			base.ConstructBoundaryList(evt);
			SPXEventQueryCollector.QueryData queryData = base.AppendSqlEventToQuery(evt);
			SPXEventQueryCollector.AppendExecutionPlan(queryData, evt);
		}

		// Token: 0x0601B1F6 RID: 111094 RVA: 0x00955344 File Offset: 0x00953544
		private void OnSqlStatementCompleted(SqlStatementCompleted evt)
		{
			ULS.SendTraceTag(1857121U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Get OnSqlStatementCompleted Event: Timestamp {0}, attache Id {1}", new object[] { evt.TimeStampUtc, evt.AttachId });
			if (evt.TimeStampUtc < this.m_lastBatchTimeUtc || (evt.TimeStampUtc == this.m_lastBatchTimeUtc && base.InBoundaryList(evt)))
			{
				return;
			}
			base.CheckSessionId(evt);
			base.ConstructBoundaryList(evt);
			string text = evt.GetAction(XEventActions.sqlserver_sql_text) as string;
			if (text == "SET STATISTICS IO ON")
			{
				return;
			}
			SPXEventQueryCollector.QueryData queryData = base.AppendSqlEventToQuery(evt);
			queryData.CPU += (ulong)evt.Cpu;
			queryData.PhysicalWrites += evt.Writes;
			SPXEventQueryCollector.QueryData queryData2 = queryData;
			queryData2.Text += evt.GetAction(XEventActions.sqlserver_sql_text) as string;
			queryData.Duration += evt.Duration;
			queryData.Procedure = "RawSqlText";
			if (queryData.CorrelationId == Guid.Empty || queryData.ScopeId == 0L)
			{
				Guid guid;
				long num;
				base.ExtractInfoFromEvent(evt, out guid, out num);
				queryData.CorrelationId = guid;
				queryData.ScopeId = num;
			}
			SPXEventQueryCollector.AppendExecutionPlan(queryData, evt);
		}
	}
}
