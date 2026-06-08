using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportTimesheetAdjustMessage
{
	private Guid m_timesheetUid;

	private Guid m_adjustmentUid;

	public Guid TimesheetUid => m_timesheetUid;

	public Guid AdjustmentUid => m_adjustmentUid;

	public ReportTimesheetAdjustMessage(Guid timesheetUid, Guid adjustmentUid)
	{
		m_timesheetUid = timesheetUid;
		m_adjustmentUid = adjustmentUid;
	}

	public override string ToString()
	{
		return string.Concat("TimesheetUid='", TimesheetUid, "'. AdjustmentUid='", AdjustmentUid, "'");
	}
}
