using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class PendingNonWorkingTimeUpdate
{
	public Guid ResoureUid { get; set; }

	public NonWorkingTime[] PendingNonWorkingTime { get; set; }

	public bool WeeklyMode { get; set; }

	public Guid TimesheetUid { get; set; }

	public PendingNonWorkingTimeUpdate(Guid resourceUid, NonWorkingTime[] nonWorkingTime, bool weeklyMode, Guid timesheetUid)
	{
		ResoureUid = resourceUid;
		PendingNonWorkingTime = nonWorkingTime;
		WeeklyMode = weeklyMode;
		TimesheetUid = timesheetUid;
	}
}
