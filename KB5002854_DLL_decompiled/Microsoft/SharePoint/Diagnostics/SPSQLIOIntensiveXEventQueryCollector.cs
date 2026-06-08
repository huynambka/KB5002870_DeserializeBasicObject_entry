using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class SPSQLIOIntensiveXEventQueryCollector : SPDenaliXEventQueryCollector
{
	private List<string> ignoredUsers;

	private string PredicateString => "Where physical_reads > 5000 OR logical_reads > 5000 " + GeneratePredicateForUsers();

	public SPSQLIOIntensiveXEventQueryCollector(string sessionName, string connString, Version sqlServerVersion)
		: base(sessionName + "_SQLIO", connString, sqlServerVersion)
	{
		ignoredUsers = new List<string>();
	}

	protected override void RegisterEvents()
	{
		List<SqlExtendedEvent> list = new List<SqlExtendedEvent>();
		list.Add(new Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents.SqlStatementCompleted());
		list.Add(new Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents.RpcCompleted());
		list.Add(new SqlBatchCompleted());
		List<SqlExtendedEvent> list2 = list;
		foreach (SqlExtendedEvent item in list2)
		{
			item.Predicate = PredicateString;
			item.RegisteredActions.Add(XEventActions.sqlserver_client_app_name);
			item.RegisteredActions.Add(XEventActions.sqlserver_request_id);
			item.RegisteredActions.Add(XEventActions.sqlserver_database_name);
			item.RegisteredActions.Add(XEventActions.sqlserver_sql_text);
			item.RegisteredActions.Add(XEventActions.sqlserver_session_id);
			item.RegisteredActions.Add(XEventActions.sqlserver_client_pid);
			item.RegisteredActions.Add(XEventActions.sqlserver_username);
			item.RegisteredActions.Add(XEventActions.sqlserver_query_plan_hash);
			item.RegisteredActions.Add(XEventActions.sqlserver_client_hostname);
		}
		XEventsSession[] sessions = m_Sessions;
		foreach (XEventsSession xEventsSession in sessions)
		{
			xEventsSession.RegisterEvent(list2);
			xEventsSession.RegisterListener<Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents.SqlStatementCompleted>(base.OnSqlStatementCompleted);
			xEventsSession.RegisterListener<Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents.RpcCompleted>(base.OnRpcCompleted);
			xEventsSession.RegisterListener<SqlBatchCompleted>(base.OnSqlBatchCompleted);
		}
	}

	public void AddIgnoredUser(string user)
	{
		if (!string.IsNullOrWhiteSpace(user))
		{
			if (user.Contains("_"))
			{
				user = user.Substring(0, user.IndexOf("_")) + "%";
			}
			if (!ignoredUsers.Contains(user))
			{
				ignoredUsers.Add(user);
			}
			XEventsSession[] sessions = m_Sessions;
			foreach (XEventsSession xEventsSession in sessions)
			{
				xEventsSession.UpdatePredicate(PredicateString);
			}
		}
	}

	private string GeneratePredicateForUsers()
	{
		string result = string.Empty;
		if (ignoredUsers != null && ignoredUsers.Count > 0)
		{
			result = "OR (";
			for (int i = 0; i < ignoredUsers.Count - 1; i++)
			{
				result += string.Format(CultureInfo.InvariantCulture, "username not like '{0}' AND ", new object[1] { ignoredUsers[i] });
			}
			result += string.Format(CultureInfo.InvariantCulture, "username not like '{0}' )", new object[1] { ignoredUsers[ignoredUsers.Count - 1] });
		}
		return result;
	}
}
