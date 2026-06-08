using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.Diagnostics;

internal abstract class SqlExtendedEvent
{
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

	private Dictionary<XEventActions, object> m_ActionValues = new Dictionary<XEventActions, object>();

	private List<XEventActions> m_RegistredActions = new List<XEventActions>();

	private Guid? m_activityId;

	private int? m_sequenceId;

	public IList<XEventActions> RegisteredActions => m_RegistredActions;

	public string Predicate { get; set; }

	public DateTime TimeStampUtc { get; set; }

	public Guid AttachId
	{
		get
		{
			if (!m_activityId.HasValue)
			{
				string text = GetAction(XEventActions.package0_attach_activity_id) as string;
				if (!string.IsNullOrEmpty(text) && text.Length > 36)
				{
					m_activityId = Guid.Parse(text.Substring(0, 36));
				}
				else
				{
					m_activityId = Guid.Empty;
				}
			}
			return m_activityId.Value;
		}
	}

	public int SequenceId
	{
		get
		{
			if (!m_sequenceId.HasValue)
			{
				string text = GetAction(XEventActions.package0_attach_activity_id) as string;
				m_sequenceId = int.Parse(text.Substring(37), CultureInfo.InvariantCulture);
			}
			return m_sequenceId.Value;
		}
	}

	public abstract string EventName { get; }

	public virtual string CreateAddEventSql()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "ADD EVENT {0} (", new object[1] { EventName }));
		if (RegisteredActions.Count > 0)
		{
			stringBuilder.Append(" Action (");
			foreach (XEventActions registeredAction in RegisteredActions)
			{
				stringBuilder.Append(FindString(registeredAction));
				stringBuilder.Append(",");
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			stringBuilder.Append(")");
		}
		stringBuilder.Append(Environment.NewLine);
		stringBuilder.Append(Predicate);
		stringBuilder.Append(" )");
		stringBuilder.Append(Environment.NewLine);
		return stringBuilder.ToString();
	}

	protected string FindString(XEventActions action)
	{
		foreach (KeyValuePair<string, XEventActions> xEventActionString in XEventActionStrings)
		{
			if (xEventActionString.Value == action)
			{
				return xEventActionString.Key;
			}
		}
		return null;
	}

	public abstract void SetData(int id, string value);

	public virtual void SetAction(string package, string name, string value)
	{
		string key = package + "." + name;
		XEventActions key2 = XEventActionStrings[key];
		m_ActionValues.Add(key2, value);
	}

	public virtual object GetAction(XEventActions action)
	{
		m_ActionValues.TryGetValue(action, out var value);
		return value;
	}

	public static byte[] ConvertStringToByteArray(string value)
	{
		return new byte[value.Length];
	}

	public static long[] ConvertStringInt64Array(string value)
	{
		return new long[value.Length / 4];
	}
}
