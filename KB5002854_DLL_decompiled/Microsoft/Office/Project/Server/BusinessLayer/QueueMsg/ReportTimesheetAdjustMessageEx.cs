using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportTimesheetAdjustMessageEx : ReportingBaseMessage
{
	private Guid TimesheetAdjustmentUid;

	public Guid TimesheetUID => m_itemUID;

	public Guid AdjustmentUID => TimesheetAdjustmentUid;

	public ReportTimesheetAdjustMessageEx(Guid timesheetUid, Guid adjustmentUid, bool isPartOfRefresh)
		: base(MessageAreaType.Timesheet, timesheetUid, isPartOfRefresh)
	{
		TimesheetAdjustmentUid = adjustmentUid;
	}

	public override string ToString()
	{
		return string.Concat("TimesheetUid='", TimesheetUID, "'. AdjustmentUid='", AdjustmentUID, "'");
	}
}
