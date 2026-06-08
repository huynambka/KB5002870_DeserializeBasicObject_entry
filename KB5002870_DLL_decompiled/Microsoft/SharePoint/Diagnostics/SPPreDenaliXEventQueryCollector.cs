using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class SPPreDenaliXEventQueryCollector : SPXEventQueryCollector
{
	public SPPreDenaliXEventQueryCollector(string sessionName, string connString, Version sqlServerVersion)
		: base(sessionName, connString, sqlServerVersion)
	{
		RegisterEvents();
	}

	protected override void RegisterEvents()
	{
		List<SqlExtendedEvent> list = new List<SqlExtendedEvent>();
		list.Add(new ModuleEnd());
		list.Add(new SqlStatementCompleted());
		list.Add(new RpcCompleted());
		List<SqlExtendedEvent> list2 = list;
		Guid empty = Guid.Empty;
		Guid guid = new Guid("FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF");
		string predicate = string.Format(CultureInfo.InvariantCulture, "Where package0.Greater_than_equal_unicode_string(sqlserver.client_app_name,'SharePoint Diagnostics:{0}') \r\n                    AND package0.Less_than_equal_unicode_string(sqlserver.client_app_name,'SharePoint Diagnostics:{1}')", new object[2] { empty, guid });
		foreach (SqlExtendedEvent item in list2)
		{
			item.Predicate = predicate;
			item.RegisteredActions.Add(XEventActions.sqlserver_client_app_name);
			item.RegisteredActions.Add(XEventActions.sqlserver_plan_handle);
			item.RegisteredActions.Add(XEventActions.sqlserver_sql_text);
			item.RegisteredActions.Add(XEventActions.sqlserver_session_id);
		}
		XEventsSession[] sessions = m_Sessions;
		foreach (XEventsSession xEventsSession in sessions)
		{
			xEventsSession.RegisterEvent(list2);
			xEventsSession.RegisterListener<SqlStatementCompleted>(OnSqlStatementCompleted);
			xEventsSession.RegisterListener<RpcCompleted>(OnRpcCompleted);
			xEventsSession.RegisterListener<ModuleEnd>(OnModuleEnd);
		}
	}

	private void OnRpcCompleted(RpcCompleted evt)
	{
		ULS.SendTraceTag(1857120u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Get RpcComplete Event: Timestamp {0}, attache Id {1}", evt.TimeStampUtc, evt.AttachId);
		if (!(evt.TimeStampUtc < m_lastBatchTimeUtc) && (!(evt.TimeStampUtc == m_lastBatchTimeUtc) || !InBoundaryList(evt)))
		{
			CheckSessionId(evt);
			ConstructBoundaryList(evt);
			QueryData queryData = AppendSqlEventToQuery(evt);
			queryData.CPU = evt.Cpu;
			queryData.PhysicalWrites = evt.Writes;
			queryData.Text = evt.GetAction(XEventActions.sqlserver_sql_text) as string;
			queryData.Duration = evt.Duration;
			queryData.EndTime = evt.TimeStampUtc;
			queryData.StartTime = evt.TimeStampUtc.AddMilliseconds(queryData.Duration * -1);
			queryData.XEventLogicReads = evt.Reads;
			queryData.ApplicationName = evt.GetAction(XEventActions.sqlserver_client_app_name) as string;
			queryData.clientHostName = evt.GetAction(XEventActions.sqlserver_client_hostname) as string;
			queryData.clientProcessID = (evt.GetAction(XEventActions.sqlserver_client_pid) as int?).GetValueOrDefault();
			queryData.sqlSecurityLoginName = evt.GetAction(XEventActions.sqlserver_username) as string;
			if (int.TryParse(evt.GetAction(XEventActions.sqlserver_client_pid) as string, out var result))
			{
				queryData.clientProcessID = result;
			}
			else
			{
				queryData.clientProcessID = 0;
			}
			if (int.TryParse(evt.GetAction(XEventActions.sqlserver_session_id) as string, out var result2))
			{
				queryData.spid = result2;
			}
			else
			{
				queryData.spid = 0;
			}
			ExtractInfoFromEvent(evt, out var correlationId, out var scopeId);
			queryData.CorrelationId = correlationId;
			queryData.ScopeId = scopeId;
			SPXEventQueryCollector.AppendExecutionPlan(queryData, evt);
			FinishProcessingQuery(evt.AttachId);
		}
	}

	private void OnModuleEnd(ModuleEnd evt)
	{
		if (!(evt.TimeStampUtc < m_lastBatchTimeUtc) && (!(evt.TimeStampUtc == m_lastBatchTimeUtc) || !InBoundaryList(evt)))
		{
			CheckSessionId(evt);
			ConstructBoundaryList(evt);
			QueryData query = AppendSqlEventToQuery(evt);
			SPXEventQueryCollector.AppendExecutionPlan(query, evt);
		}
	}

	private void OnSqlStatementCompleted(SqlStatementCompleted evt)
	{
		ULS.SendTraceTag(1857121u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Get OnSqlStatementCompleted Event: Timestamp {0}, attache Id {1}", evt.TimeStampUtc, evt.AttachId);
		if (evt.TimeStampUtc < m_lastBatchTimeUtc || (evt.TimeStampUtc == m_lastBatchTimeUtc && InBoundaryList(evt)))
		{
			return;
		}
		CheckSessionId(evt);
		ConstructBoundaryList(evt);
		string text = evt.GetAction(XEventActions.sqlserver_sql_text) as string;
		if (!(text == "SET STATISTICS IO ON"))
		{
			QueryData queryData = AppendSqlEventToQuery(evt);
			queryData.CPU += evt.Cpu;
			queryData.PhysicalWrites += evt.Writes;
			queryData.Text += evt.GetAction(XEventActions.sqlserver_sql_text) as string;
			queryData.Duration += evt.Duration;
			queryData.Procedure = "RawSqlText";
			if (queryData.CorrelationId == Guid.Empty || queryData.ScopeId == 0)
			{
				ExtractInfoFromEvent(evt, out var correlationId, out var scopeId);
				queryData.CorrelationId = correlationId;
				queryData.ScopeId = scopeId;
			}
			SPXEventQueryCollector.AppendExecutionPlan(queryData, evt);
		}
	}
}
