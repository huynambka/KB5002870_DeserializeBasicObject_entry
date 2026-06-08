using System;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Services.Administration;

internal static class SqlStatsColumns
{
	public const string ServerId = "ServerId";

	public const string ServerName = "ServerName";

	public const string DatabaseName = "database_name";

	public const string EndTime = "end_time";

	public const string StartTime = "start_time";

	public const string ConnectionFailureCount = "connection_failure_count";

	public const string SuccessCount = "success_count";

	public const string TerminatedConnectionCount = "terminated_connection_count";

	public const string ThrottledConnectionCount = "throttled_connection_count";

	public const string TotalFailureCount = "total_failure_count";

	public const string EventCategory = "event_category";

	public const string EventType = "event_type";

	public const string EventSubtype = "event_subtype";

	public const string EventSubtypeDescription = "event_subtype_desc";

	public const string Severity = "severity";

	public const string EventCount = "event_count";

	public const string Description = "description";

	public const int NameColumnSize = 128;

	public const int MaxSize = 4000;

	public static T GetValue<T>(IList<object> list, int index)
	{
		object obj = list[index];
		if (Convert.IsDBNull(obj))
		{
			return default(T);
		}
		return (T)obj;
	}
}
