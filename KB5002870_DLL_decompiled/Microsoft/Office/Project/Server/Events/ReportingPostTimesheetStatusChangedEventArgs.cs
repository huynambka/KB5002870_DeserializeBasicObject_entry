using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPostTimesheetStatusChangedEventArgs : PostEventArgs
{
	private Guid m_timesheetGuid;

	private TimesheetEnum.Status m_timesheetStatus;

	private DateTime m_modifiedDate;

	private Guid m_resourceGuid;

	private string m_resourceName;

	public Guid TimesheetGuid => m_timesheetGuid;

	public TimesheetEnum.Status TimesheetStatus => m_timesheetStatus;

	public DateTime ModifiedDate => m_modifiedDate;

	public Guid ResourceGuid => m_resourceGuid;

	public string ResourceName => m_resourceName;

	protected ReportingPostTimesheetStatusChangedEventArgs()
	{
	}

	public ReportingPostTimesheetStatusChangedEventArgs(Guid timesheetGuid, TimesheetEnum.Status timesheetStatus, DateTime modifiedDate, Guid resourceGuid, string resourceName)
	{
		m_timesheetGuid = timesheetGuid;
		m_timesheetStatus = timesheetStatus;
		m_modifiedDate = modifiedDate;
		m_resourceGuid = resourceGuid;
		m_resourceName = resourceName;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "TimesheetGuid='{0}'. TimesheetStatus='{1}'. ModifiedDate='{2}'. ResourceGuid='{3}'. ResourceName='{4}'.", TimesheetGuid, TimesheetStatus, ModifiedDate, ResourceGuid, ResourceName);
	}
}
