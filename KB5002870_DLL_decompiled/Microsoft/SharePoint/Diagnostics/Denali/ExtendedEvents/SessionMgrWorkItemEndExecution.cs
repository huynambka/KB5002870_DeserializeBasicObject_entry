using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SessionMgrWorkItemEndExecution : SqlDenaliExtendedEvent
{
	public SqlserverSessionMgrWorkItemType Type { get; set; }

	public SqlserverSessionMgrWorkItemPriority Priority { get; set; }

	public DateTime CreationTime { get; set; }

	public override string EventName => "sqlserver.session_mgr_work_item_end_execution";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Type = (SqlserverSessionMgrWorkItemType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Priority = (SqlserverSessionMgrWorkItemPriority)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			CreationTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
