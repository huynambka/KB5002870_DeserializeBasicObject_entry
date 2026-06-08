using System;
using Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

namespace Microsoft.SharePoint.Diagnostics;

internal class SPDenaliXEventQueryCollector : SPXEventQueryCollector
{
	public SPDenaliXEventQueryCollector(string sessionName, string connString, Version sqlServerVersion)
		: base(sessionName, connString, sqlServerVersion)
	{
		RegisterEvents();
	}

	protected override void RegisterEvents()
	{
	}

	internal void OnRpcCompleted(Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents.RpcCompleted evt)
	{
		ULS.SendTraceTag(1079258u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "Get RpcComplete Event: Timestamp {0}, attache Id {1}", evt.TimeStampUtc, evt.AttachId);
		if (!(evt.TimeStampUtc < m_lastBatchTimeUtc) && (!(evt.TimeStampUtc == m_lastBatchTimeUtc) || !InBoundaryList(evt)))
		{
			ConstructBoundaryList(evt);
			QueryData queryData = AppendSqlEventToQuery(evt);
			queryData.CPU = evt.CpuTime / 1000;
			queryData.PhysicalWrites = evt.Writes;
			queryData.Text = evt.Statement;
			queryData.Duration = (long)evt.Duration / 1000L;
			if (evt.ObjectName.Equals("sp_executesql", StringComparison.OrdinalIgnoreCase))
			{
				queryData.Procedure = "RawSqlText";
			}
			else
			{
				queryData.Procedure = evt.ObjectName;
			}
			queryData.DatabaseName = evt.GetAction(XEventActions.sqlserver_database_name) as string;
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
			FinishProcessingQuery(evt.AttachId);
		}
	}

	internal void OnModuleEnd(Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents.ModuleEnd evt)
	{
		if (!(evt.TimeStampUtc < m_lastBatchTimeUtc) && (!(evt.TimeStampUtc == m_lastBatchTimeUtc) || !InBoundaryList(evt)))
		{
			ConstructBoundaryList(evt);
			QueryData query = AppendSqlEventToQuery(evt);
			SPXEventQueryCollector.AppendExecutionPlan(query, evt);
		}
	}

	internal void OnSqlStatementCompleted(Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents.SqlStatementCompleted evt)
	{
		ULS.SendTraceTag(1079259u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "Get OnSqlStatementCompleted Event: Timestamp {0}, attache Id {1}", evt.TimeStampUtc, evt.AttachId);
		if (!(evt.TimeStampUtc < m_lastBatchTimeUtc) && (!(evt.TimeStampUtc == m_lastBatchTimeUtc) || !InBoundaryList(evt)))
		{
			ConstructBoundaryList(evt);
			string text = evt.GetAction(XEventActions.sqlserver_sql_text) as string;
			if (!(text == "SET STATISTICS IO ON"))
			{
				QueryData query = AppendSqlEventToQuery(evt);
				SPXEventQueryCollector.AppendExecutionPlan(query, evt);
			}
		}
	}

	internal void OnSqlBatchCompleted(SqlBatchCompleted evt)
	{
		ULS.SendTraceTag(1857119u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "Get OnSqlBatchCompleted Event: Timestamp {0}, attache Id {1}", evt.TimeStampUtc, evt.AttachId);
		if (evt.TimeStampUtc < m_lastBatchTimeUtc || (evt.TimeStampUtc == m_lastBatchTimeUtc && InBoundaryList(evt)))
		{
			return;
		}
		ConstructBoundaryList(evt);
		string text = evt.GetAction(XEventActions.sqlserver_sql_text) as string;
		if (!(text == "SET STATISTICS IO ON"))
		{
			QueryData queryData = AppendSqlEventToQuery(evt);
			queryData.CPU += evt.CpuTime / 1000;
			queryData.PhysicalWrites += evt.Writes;
			queryData.Text += evt.BatchText;
			queryData.Duration = (long)evt.Duration / 1000L;
			queryData.Procedure = "RawSqlText";
			queryData.EndTime = evt.TimeStampUtc;
			queryData.StartTime = evt.TimeStampUtc.AddMilliseconds(queryData.Duration * -1);
			queryData.XEventLogicReads = evt.LogicalReads + evt.PhysicalReads;
			queryData.ApplicationName = evt.GetAction(XEventActions.sqlserver_client_app_name) as string;
			queryData.clientHostName = evt.GetAction(XEventActions.sqlserver_client_hostname) as string;
			queryData.sqlSecurityLoginName = evt.GetAction(XEventActions.sqlserver_username) as string;
			queryData.DatabaseName = evt.GetAction(XEventActions.sqlserver_database_name) as string;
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
			if (queryData.CorrelationId == Guid.Empty || queryData.ScopeId == 0)
			{
				ExtractInfoFromEvent(evt, out var correlationId, out var scopeId);
				queryData.CorrelationId = correlationId;
				queryData.ScopeId = scopeId;
			}
			FinishProcessingQuery(evt.AttachId);
		}
	}
}
