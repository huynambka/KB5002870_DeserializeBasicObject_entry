using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportTimesheetStatusSyncMessageEx : ReportingBaseMessage
{
	private DateTime ChangedDate;

	private Guid ResUid;

	private string ResName;

	private TimesheetEnum.Status Status;

	public Guid TimesheetUID => m_itemUID;

	public TimesheetEnum.Status TimesheetStatus => Status;

	public DateTime ModifiedDate => ChangedDate;

	public Guid ResourceUID => ResUid;

	public string ResourceName => ResName;

	public ReportTimesheetStatusSyncMessageEx(Guid timesheetUid, TimesheetEnum.Status timesheetStatus, DateTime modifiedDate, Guid resourceUid, string resourceName, bool isPartOfRefresh)
		: base(MessageAreaType.Timesheet, timesheetUid, isPartOfRefresh)
	{
		ChangedDate = modifiedDate;
		ResUid = resourceUid;
		ResName = resourceName;
		Status = timesheetStatus;
	}

	public override string ToString()
	{
		return string.Concat("TimesheetUid='", TimesheetUID, "'. TimesheetStatus='", TimesheetStatus, "'. ModifiedDate='", ModifiedDate, "'. ResourceUid='", ResourceUID, "'");
	}
}
