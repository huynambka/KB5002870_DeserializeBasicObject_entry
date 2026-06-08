using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportTimesheetStatusSyncMessage
{
	private Guid m_timesheetUid;

	private TimesheetEnum.Status m_timesheetStatus;

	private DateTime m_modifiedDate;

	private Guid m_resourceUid;

	private string m_resourceName;

	public Guid TimesheetUid => m_timesheetUid;

	public TimesheetEnum.Status TimesheetStatus => m_timesheetStatus;

	public DateTime ModifiedDate => m_modifiedDate;

	public Guid ResourceUid => m_resourceUid;

	public string ResourceName => m_resourceName;

	public ReportTimesheetStatusSyncMessage(Guid timesheetUid, TimesheetEnum.Status timesheetStatus, DateTime modifiedDate, Guid resourceUid, string resourceName)
	{
		m_timesheetUid = timesheetUid;
		m_timesheetStatus = timesheetStatus;
		m_modifiedDate = modifiedDate;
		m_resourceUid = resourceUid;
		m_resourceName = resourceName;
	}

	public override string ToString()
	{
		return string.Concat("TimesheetUid='", TimesheetUid, "'. TimesheetStatus='", TimesheetStatus, "'. ModifiedDate='", ModifiedDate, "'. ResourceUid='", ResourceUid, "'");
	}
}
