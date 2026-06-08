using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPostTimesheetAdjustedEventArgs : PostEventArgs
{
	private Guid m_timesheetGuid;

	private Guid m_adjustmentGuid;

	public Guid TimesheetGuid => m_timesheetGuid;

	public Guid AdjustmentGuid => m_adjustmentGuid;

	protected ReportingPostTimesheetAdjustedEventArgs()
	{
	}

	public ReportingPostTimesheetAdjustedEventArgs(Guid timesheetGuid, Guid adjustmentGuid)
	{
		m_timesheetGuid = timesheetGuid;
		m_adjustmentGuid = adjustmentGuid;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "TimesheetGuid='{0}'. AdjustmentGuid='{1}'.", new object[2] { TimesheetGuid, AdjustmentGuid });
	}
}
