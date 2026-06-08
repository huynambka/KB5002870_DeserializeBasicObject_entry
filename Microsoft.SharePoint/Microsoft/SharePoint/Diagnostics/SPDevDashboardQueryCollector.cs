using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BCF RID: 11215
	internal class SPDevDashboardQueryCollector : SPDenaliXEventQueryCollector
	{
		// Token: 0x0601B1F0 RID: 111088 RVA: 0x00954E00 File Offset: 0x00953000
		public SPDevDashboardQueryCollector(string sessionName, string connString, Version sqlServerVersion)
			: base(sessionName, connString, sqlServerVersion)
		{
		}

		// Token: 0x0601B1F1 RID: 111089 RVA: 0x00954E0C File Offset: 0x0095300C
		protected override void RegisterEvents()
		{
			List<SqlExtendedEvent> list = new List<SqlExtendedEvent>
			{
				new SqlStatementCompleted(),
				new RpcCompleted(),
				new SqlBatchCompleted()
			};
			bool isSqlAzure = this.m_Sessions[this.m_CurrentSession].SqlSession.IsSqlAzure;
			if (!isSqlAzure)
			{
				list.Add(new ModuleEnd());
			}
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
				xeventsSession.RegisterListener<SqlStatementCompleted>(new Action<SqlStatementCompleted>(base.OnSqlStatementCompleted));
				xeventsSession.RegisterListener<RpcCompleted>(new Action<RpcCompleted>(base.OnRpcCompleted));
				if (!isSqlAzure)
				{
					xeventsSession.RegisterListener<ModuleEnd>(new Action<ModuleEnd>(base.OnModuleEnd));
				}
				xeventsSession.RegisterListener<SqlBatchCompleted>(new Action<SqlBatchCompleted>(base.OnSqlBatchCompleted));
			}
		}
	}
}
