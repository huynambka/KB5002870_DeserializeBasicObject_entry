using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportTimesheetDeleteMessageEx : ReportingBaseMessage
{
	public Guid TimesheetUID => m_itemUID;

	public ReportTimesheetDeleteMessageEx(Guid timesheetUid, bool isPartOfRefresh)
		: base(MessageAreaType.Timesheet, timesheetUid, isPartOfRefresh)
	{
	}

	public override string ToString()
	{
		return string.Concat("TimesheetUid='", TimesheetUID, "'");
	}
}
