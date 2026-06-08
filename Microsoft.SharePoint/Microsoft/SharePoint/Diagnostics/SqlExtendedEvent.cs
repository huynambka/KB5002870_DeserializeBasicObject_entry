using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x0200281B RID: 10267
	internal abstract class SqlExtendedEvent
	{
		// Token: 0x17007491 RID: 29841
		// (get) Token: 0x0601830C RID: 99084 RVA: 0x0092116D File Offset: 0x0091F36D
		public IList<XEventActions> RegisteredActions
		{
			get
			{
				return this.m_RegistredActions;
			}
		}

		// Token: 0x17007492 RID: 29842
		// (get) Token: 0x0601830D RID: 99085 RVA: 0x00921175 File Offset: 0x0091F375
		// (set) Token: 0x0601830E RID: 99086 RVA: 0x0092117D File Offset: 0x0091F37D
		public string Predicate { get; set; }

		// Token: 0x17007493 RID: 29843
		// (get) Token: 0x0601830F RID: 99087 RVA: 0x00921186 File Offset: 0x0091F386
		// (set) Token: 0x06018310 RID: 99088 RVA: 0x0092118E File Offset: 0x0091F38E
		public DateTime TimeStampUtc { get; set; }

		// Token: 0x17007494 RID: 29844
		// (get) Token: 0x06018311 RID: 99089 RVA: 0x00921198 File Offset: 0x0091F398
		public Guid AttachId
		{
			get
			{
				if (this.m_activityId == null)
				{
					string text = this.GetAction(XEventActions.package0_attach_activity_id) as string;
					if (!string.IsNullOrEmpty(text) && text.Length > 36)
					{
						this.m_activityId = new Guid?(Guid.Parse(text.Substring(0, 36)));
					}
					else
					{
						this.m_activityId = new Guid?(Guid.Empty);
					}
				}
				return this.m_activityId.Value;
			}
		}

		// Token: 0x17007495 RID: 29845
		// (get) Token: 0x06018312 RID: 99090 RVA: 0x00921208 File Offset: 0x0091F408
		public int SequenceId
		{
			get
			{
				if (this.m_sequenceId == null)
				{
					string text = this.GetAction(XEventActions.package0_attach_activity_id) as string;
					this.m_sequenceId = new int?(int.Parse(text.Substring(37), CultureInfo.InvariantCulture));
				}
				return this.m_sequenceId.Value;
			}
		}

		// Token: 0x17007496 RID: 29846
		// (get) Token: 0x06018313 RID: 99091
		public abstract string EventName { get; }

		// Token: 0x06018314 RID: 99092 RVA: 0x00921258 File Offset: 0x0091F458
		public virtual string CreateAddEventSql()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "ADD EVENT {0} (", new object[] { this.EventName }));
			if (this.RegisteredActions.Count > 0)
			{
				stringBuilder.Append(" Action (");
				foreach (XEventActions xeventActions in this.RegisteredActions)
				{
					stringBuilder.Append(this.FindString(xeventActions));
					stringBuilder.Append(",");
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
				stringBuilder.Append(")");
			}
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append(this.Predicate);
			stringBuilder.Append(" )");
			stringBuilder.Append(Environment.NewLine);
			return stringBuilder.ToString();
		}

		// Token: 0x06018315 RID: 99093 RVA: 0x00921354 File Offset: 0x0091F554
		protected string FindString(XEventActions action)
		{
			foreach (KeyValuePair<string, XEventActions> keyValuePair in SqlExtendedEvent.XEventActionStrings)
			{
				if (keyValuePair.Value == action)
				{
					return keyValuePair.Key;
				}
			}
			return null;
		}

		// Token: 0x06018316 RID: 99094
		public abstract void SetData(int id, string value);

		// Token: 0x06018317 RID: 99095 RVA: 0x009213B8 File Offset: 0x0091F5B8
		public virtual void SetAction(string package, string name, string value)
		{
			string text = package + "." + name;
			XEventActions xeventActions = SqlExtendedEvent.XEventActionStrings[text];
			this.m_ActionValues.Add(xeventActions, value);
		}

		// Token: 0x06018318 RID: 99096 RVA: 0x009213EC File Offset: 0x0091F5EC
		public virtual object GetAction(XEventActions action)
		{
			object obj;
			this.m_ActionValues.TryGetValue(action, out obj);
			return obj;
		}

		// Token: 0x06018319 RID: 99097 RVA: 0x00921409 File Offset: 0x0091F609
		public static byte[] ConvertStringToByteArray(string value)
		{
			return new byte[value.Length];
		}

		// Token: 0x0601831A RID: 99098 RVA: 0x00921416 File Offset: 0x0091F616
		public static long[] ConvertStringInt64Array(string value)
		{
			return new long[value.Length / 4];
		}

		// Token: 0x040104CB RID: 66763
		public static Dictionary<string, XEventActions> XEventActionStrings = new Dictionary<string, XEventActions>
		{
			{
				"package0.attach_activity_id",
				XEventActions.package0_attach_activity_id
			},
			{
				"package0.attach_activity_id_xfer",
				XEventActions.package0_attach_activity_id_xfer
			},
			{
				"package0.callstack",
				XEventActions.package0_callstack
			},
			{
				"package0.collect_cpu_cycle_time",
				XEventActions.package0_collect_cpu_cycle_time
			},
			{
				"package0.collect_current_thread_id",
				XEventActions.package0_collect_current_thread_id
			},
			{
				"package0.collect_system_time",
				XEventActions.package0_collect_system_time
			},
			{
				"package0.debug_break",
				XEventActions.package0_debug_break
			},
			{
				"package0.event_sequence",
				XEventActions.package0_event_sequence
			},
			{
				"package0.last_error",
				XEventActions.package0_last_error
			},
			{
				"package0.process_id",
				XEventActions.package0_process_id
			},
			{
				"sqlos.cpu_id",
				XEventActions.sqlos_cpu_id
			},
			{
				"sqlos.numa_node_id",
				XEventActions.sqlos_numa_node_id
			},
			{
				"sqlos.scheduler_address",
				XEventActions.sqlos_scheduler_address
			},
			{
				"sqlos.scheduler_id",
				XEventActions.sqlos_scheduler_id
			},
			{
				"sqlos.system_thread_id",
				XEventActions.sqlos_system_thread_id
			},
			{
				"sqlos.task_address",
				XEventActions.sqlos_task_address
			},
			{
				"sqlos.task_elapsed_quantum",
				XEventActions.sqlos_task_elapsed_quantum
			},
			{
				"sqlos.task_resource_group_id",
				XEventActions.sqlos_task_resource_group_id
			},
			{
				"sqlos.task_resource_pool_id",
				XEventActions.sqlos_task_resource_pool_id
			},
			{
				"sqlos.task_time",
				XEventActions.sqlos_task_time
			},
			{
				"sqlos.worker_address",
				XEventActions.sqlos_worker_address
			},
			{
				"sqlserver.client_app_name",
				XEventActions.sqlserver_client_app_name
			},
			{
				"sqlserver.client_connection_id",
				XEventActions.sqlserver_client_connection_id
			},
			{
				"sqlserver.client_hostname",
				XEventActions.sqlserver_client_hostname
			},
			{
				"sqlserver.client_pid",
				XEventActions.sqlserver_client_pid
			},
			{
				"sqlserver.context_info",
				XEventActions.sqlserver_context_info
			},
			{
				"sqlserver.create_dump_all_threads",
				XEventActions.sqlserver_create_dump_all_threads
			},
			{
				"sqlserver.create_dump_single_thread",
				XEventActions.sqlserver_create_dump_single_thread
			},
			{
				"sqlserver.database_id",
				XEventActions.sqlserver_database_id
			},
			{
				"sqlserver.database_name",
				XEventActions.sqlserver_database_name
			},
			{
				"sqlserver.is_system",
				XEventActions.sqlserver_is_system
			},
			{
				"sqlserver.nt_username",
				XEventActions.sqlserver_nt_username
			},
			{
				"sqlserver.plan_handle",
				XEventActions.sqlserver_plan_handle
			},
			{
				"sqlserver.query_hash",
				XEventActions.sqlserver_query_hash
			},
			{
				"sqlserver.query_plan_hash",
				XEventActions.sqlserver_query_plan_hash
			},
			{
				"sqlserver.request_id",
				XEventActions.sqlserver_request_id
			},
			{
				"sqlserver.server_instance_name",
				XEventActions.sqlserver_server_instance_name
			},
			{
				"sqlserver.server_principal_name",
				XEventActions.sqlserver_server_principal_name
			},
			{
				"sqlserver.server_principal_sid",
				XEventActions.sqlserver_server_principal_sid
			},
			{
				"sqlserver.session_id",
				XEventActions.sqlserver_session_id
			},
			{
				"sqlserver.session_nt_username",
				XEventActions.sqlserver_session_nt_username
			},
			{
				"sqlserver.session_resource_group_id",
				XEventActions.sqlserver_session_resource_group_id
			},
			{
				"sqlserver.session_resource_pool_id",
				XEventActions.sqlserver_session_resource_pool_id
			},
			{
				"sqlserver.session_server_principal_name",
				XEventActions.sqlserver_session_server_principal_name
			},
			{
				"sqlserver.sql_text",
				XEventActions.sqlserver_sql_text
			},
			{
				"sqlserver.transaction_id",
				XEventActions.sqlserver_transaction_id
			},
			{
				"sqlserver.transaction_sequence",
				XEventActions.sqlserver_transaction_sequence
			},
			{
				"sqlserver.tsql_frame",
				XEventActions.sqlserver_tsql_frame
			},
			{
				"sqlserver.tsql_stack",
				XEventActions.sqlserver_tsql_stack
			},
			{
				"sqlserver.username",
				XEventActions.sqlserver_username
			},
			{
				"sqlos.node_id",
				XEventActions.sqlos_numa_node_id
			},
			{
				"sqlos.sos_context",
				XEventActions.sqlos_sos_context
			},
			{
				"sqlserver.database_context",
				XEventActions.sqlserver_database_context
			}
		};

		// Token: 0x040104CC RID: 66764
		private Dictionary<XEventActions, object> m_ActionValues = new Dictionary<XEventActions, object>();

		// Token: 0x040104CD RID: 66765
		private List<XEventActions> m_RegistredActions = new List<XEventActions>();

		// Token: 0x040104CE RID: 66766
		private Guid? m_activityId;

		// Token: 0x040104CF RID: 66767
		private int? m_sequenceId;
	}
}
