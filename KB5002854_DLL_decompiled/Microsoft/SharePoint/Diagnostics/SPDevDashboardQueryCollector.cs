using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

namespace Microsoft.SharePoint.Diagnostics;

internal class SPDevDashboardQueryCollector : SPDenaliXEventQueryCollector
{
	public SPDevDashboardQueryCollector(string sessionName, string connString, Version sqlServerVersion)
		: base(sessionName, connString, sqlServerVersion)
	{
	}

	protected override void RegisterEvents()
	{
		List<SqlExtendedEvent> list = new List<SqlExtendedEvent>();
		list.Add(new Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents.SqlStatementCompleted());
		list.Add(new Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents.RpcCompleted());
		list.Add(new SqlBatchCompleted());
		List<SqlExtendedEvent> list2 = list;
		bool isSqlAzure = m_Sessions[m_CurrentSession].SqlSession.IsSqlAzure;
		if (!isSqlAzure)
		{
			list2.Add(new Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents.ModuleEnd());
		}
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
			xEventsSession.RegisterListener<Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents.SqlStatementCompleted>(base.OnSqlStatementCompleted);
			xEventsSession.RegisterListener<Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents.RpcCompleted>(base.OnRpcCompleted);
			if (!isSqlAzure)
			{
				xEventsSession.RegisterListener<Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents.ModuleEnd>(base.OnModuleEnd);
			}
			xEventsSession.RegisterListener<SqlBatchCompleted>(base.OnSqlBatchCompleted);
		}
	}
}
