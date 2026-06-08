using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BCE RID: 11214
	internal sealed class SPSQLIOIntensiveXEventQueryCollector : SPDenaliXEventQueryCollector
	{
		// Token: 0x0601B1EB RID: 111083 RVA: 0x00954B3D File Offset: 0x00952D3D
		public SPSQLIOIntensiveXEventQueryCollector(string sessionName, string connString, Version sqlServerVersion)
			: base(sessionName + "_SQLIO", connString, sqlServerVersion)
		{
			this.ignoredUsers = new List<string>();
		}

		// Token: 0x0601B1EC RID: 111084 RVA: 0x00954B60 File Offset: 0x00952D60
		protected override void RegisterEvents()
		{
			List<SqlExtendedEvent> list = new List<SqlExtendedEvent>
			{
				new SqlStatementCompleted(),
				new RpcCompleted(),
				new SqlBatchCompleted()
			};
			foreach (SqlExtendedEvent sqlExtendedEvent in list)
			{
				sqlExtendedEvent.Predicate = this.PredicateString;
				sqlExtendedEvent.RegisteredActions.Add(XEventActions.sqlserver_client_app_name);
				sqlExtendedEvent.RegisteredActions.Add(XEventActions.sqlserver_request_id);
				sqlExtendedEvent.RegisteredActions.Add(XEventActions.sqlserver_database_name);
				sqlExtendedEvent.RegisteredActions.Add(XEventActions.sqlserver_sql_text);
				sqlExtendedEvent.RegisteredActions.Add(XEventActions.sqlserver_session_id);
				sqlExtendedEvent.RegisteredActions.Add(XEventActions.sqlserver_client_pid);
				sqlExtendedEvent.RegisteredActions.Add(XEventActions.sqlserver_username);
				sqlExtendedEvent.RegisteredActions.Add(XEventActions.sqlserver_query_plan_hash);
				sqlExtendedEvent.RegisteredActions.Add(XEventActions.sqlserver_client_hostname);
			}
			foreach (XEventsSession xeventsSession in this.m_Sessions)
			{
				xeventsSession.RegisterEvent(list);
				xeventsSession.RegisterListener<SqlStatementCompleted>(new Action<SqlStatementCompleted>(base.OnSqlStatementCompleted));
				xeventsSession.RegisterListener<RpcCompleted>(new Action<RpcCompleted>(base.OnRpcCompleted));
				xeventsSession.RegisterListener<SqlBatchCompleted>(new Action<SqlBatchCompleted>(base.OnSqlBatchCompleted));
			}
		}

		// Token: 0x0601B1ED RID: 111085 RVA: 0x00954CB8 File Offset: 0x00952EB8
		public void AddIgnoredUser(string user)
		{
			if (string.IsNullOrWhiteSpace(user))
			{
				return;
			}
			if (user.Contains("_"))
			{
				user = user.Substring(0, user.IndexOf("_")) + "%";
			}
			if (!this.ignoredUsers.Contains(user))
			{
				this.ignoredUsers.Add(user);
			}
			foreach (XEventsSession xeventsSession in this.m_Sessions)
			{
				xeventsSession.UpdatePredicate(this.PredicateString);
			}
		}

		// Token: 0x17008A35 RID: 35381
		// (get) Token: 0x0601B1EE RID: 111086 RVA: 0x00954D38 File Offset: 0x00952F38
		private string PredicateString
		{
			get
			{
				return "Where physical_reads > 5000 OR logical_reads > 5000 " + this.GeneratePredicateForUsers();
			}
		}

		// Token: 0x0601B1EF RID: 111087 RVA: 0x00954D4C File Offset: 0x00952F4C
		private string GeneratePredicateForUsers()
		{
			string text = string.Empty;
			if (this.ignoredUsers != null && this.ignoredUsers.Count > 0)
			{
				text = "OR (";
				for (int i = 0; i < this.ignoredUsers.Count - 1; i++)
				{
					text += string.Format(CultureInfo.InvariantCulture, "username not like '{0}' AND ", new object[] { this.ignoredUsers[i] });
				}
				text += string.Format(CultureInfo.InvariantCulture, "username not like '{0}' )", new object[] { this.ignoredUsers[this.ignoredUsers.Count - 1] });
			}
			return text;
		}

		// Token: 0x04011E24 RID: 73252
		private List<string> ignoredUsers;
	}
}
