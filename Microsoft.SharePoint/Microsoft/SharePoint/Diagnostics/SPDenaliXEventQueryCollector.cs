using System;
using Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BCD RID: 11213
	internal class SPDenaliXEventQueryCollector : SPXEventQueryCollector
	{
		// Token: 0x0601B1E5 RID: 111077 RVA: 0x0095468C File Offset: 0x0095288C
		public SPDenaliXEventQueryCollector(string sessionName, string connString, Version sqlServerVersion)
			: base(sessionName, connString, sqlServerVersion)
		{
			this.RegisterEvents();
		}

		// Token: 0x0601B1E6 RID: 111078 RVA: 0x0095469D File Offset: 0x0095289D
		protected override void RegisterEvents()
		{
		}

		// Token: 0x0601B1E7 RID: 111079 RVA: 0x009546A0 File Offset: 0x009528A0
		internal void OnRpcCompleted(RpcCompleted evt)
		{
			ULS.SendTraceTag(1079258U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "Get RpcComplete Event: Timestamp {0}, attache Id {1}", new object[] { evt.TimeStampUtc, evt.AttachId });
			if (evt.TimeStampUtc < this.m_lastBatchTimeUtc || (evt.TimeStampUtc == this.m_lastBatchTimeUtc && base.InBoundaryList(evt)))
			{
				return;
			}
			base.ConstructBoundaryList(evt);
			SPXEventQueryCollector.QueryData queryData = base.AppendSqlEventToQuery(evt);
			queryData.CPU = evt.CpuTime / 1000UL;
			queryData.PhysicalWrites = evt.Writes;
			queryData.Text = evt.Statement;
			queryData.Duration = (long)(evt.Duration / 1000UL);
			if (evt.ObjectName.Equals("sp_executesql", StringComparison.OrdinalIgnoreCase))
			{
				queryData.Procedure = "RawSqlText";
			}
			else
			{
				queryData.Procedure = evt.ObjectName;
			}
			queryData.DatabaseName = evt.GetAction(XEventActions.sqlserver_database_name) as string;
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
			base.FinishProcessingQuery(evt.AttachId);
		}

		// Token: 0x0601B1E8 RID: 111080 RVA: 0x0095481C File Offset: 0x00952A1C
		internal void OnModuleEnd(ModuleEnd evt)
		{
			if (evt.TimeStampUtc < this.m_lastBatchTimeUtc || (evt.TimeStampUtc == this.m_lastBatchTimeUtc && base.InBoundaryList(evt)))
			{
				return;
			}
			base.ConstructBoundaryList(evt);
			SPXEventQueryCollector.QueryData queryData = base.AppendSqlEventToQuery(evt);
			SPXEventQueryCollector.AppendExecutionPlan(queryData, evt);
		}

		// Token: 0x0601B1E9 RID: 111081 RVA: 0x00954870 File Offset: 0x00952A70
		internal void OnSqlStatementCompleted(SqlStatementCompleted evt)
		{
			ULS.SendTraceTag(1079259U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "Get OnSqlStatementCompleted Event: Timestamp {0}, attache Id {1}", new object[] { evt.TimeStampUtc, evt.AttachId });
			if (evt.TimeStampUtc < this.m_lastBatchTimeUtc || (evt.TimeStampUtc == this.m_lastBatchTimeUtc && base.InBoundaryList(evt)))
			{
				return;
			}
			base.ConstructBoundaryList(evt);
			string text = evt.GetAction(XEventActions.sqlserver_sql_text) as string;
			if (text == "SET STATISTICS IO ON")
			{
				return;
			}
			SPXEventQueryCollector.QueryData queryData = base.AppendSqlEventToQuery(evt);
			SPXEventQueryCollector.AppendExecutionPlan(queryData, evt);
		}

		// Token: 0x0601B1EA RID: 111082 RVA: 0x0095491C File Offset: 0x00952B1C
		internal void OnSqlBatchCompleted(SqlBatchCompleted evt)
		{
			ULS.SendTraceTag(1857119U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "Get OnSqlBatchCompleted Event: Timestamp {0}, attache Id {1}", new object[] { evt.TimeStampUtc, evt.AttachId });
			if (evt.TimeStampUtc < this.m_lastBatchTimeUtc || (evt.TimeStampUtc == this.m_lastBatchTimeUtc && base.InBoundaryList(evt)))
			{
				return;
			}
			base.ConstructBoundaryList(evt);
			string text = evt.GetAction(XEventActions.sqlserver_sql_text) as string;
			if (text == "SET STATISTICS IO ON")
			{
				return;
			}
			SPXEventQueryCollector.QueryData queryData = base.AppendSqlEventToQuery(evt);
			queryData.CPU += evt.CpuTime / 1000UL;
			queryData.PhysicalWrites += evt.Writes;
			SPXEventQueryCollector.QueryData queryData2 = queryData;
			queryData2.Text += evt.BatchText;
			queryData.Duration = (long)(evt.Duration / 1000UL);
			queryData.Procedure = "RawSqlText";
			queryData.EndTime = evt.TimeStampUtc;
			queryData.StartTime = evt.TimeStampUtc.AddMilliseconds((double)(queryData.Duration * -1L));
			queryData.XEventLogicReads = evt.LogicalReads + evt.PhysicalReads;
			queryData.ApplicationName = evt.GetAction(XEventActions.sqlserver_client_app_name) as string;
			queryData.clientHostName = evt.GetAction(XEventActions.sqlserver_client_hostname) as string;
			queryData.sqlSecurityLoginName = evt.GetAction(XEventActions.sqlserver_username) as string;
			queryData.DatabaseName = evt.GetAction(XEventActions.sqlserver_database_name) as string;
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
			if (queryData.CorrelationId == Guid.Empty || queryData.ScopeId == 0L)
			{
				Guid guid;
				long num3;
				base.ExtractInfoFromEvent(evt, out guid, out num3);
				queryData.CorrelationId = guid;
				queryData.ScopeId = num3;
			}
			base.FinishProcessingQuery(evt.AttachId);
		}
	}
}
