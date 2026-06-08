using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPostTimesheetPeriodChangedEventArgs : PostEventArgs
{
	private Guid m_periodGuid;

	private DateTime m_periodStartDate;

	private DateTime m_periodEndDate;

	private string m_periodName;

	private TimesheetEnum.PeriodState m_periodStatus;

	public Guid PeriodGuid => m_periodGuid;

	public DateTime PeriodStartDate => m_periodStartDate;

	public DateTime PeriodEndDate => m_periodEndDate;

	public string PeriodName => m_periodName;

	public TimesheetEnum.PeriodState PeriodStatus => m_periodStatus;

	protected ReportingPostTimesheetPeriodChangedEventArgs()
	{
	}

	public ReportingPostTimesheetPeriodChangedEventArgs(Guid periodGuid, DateTime periodStartDate, DateTime periodEndDate, string periodName, TimesheetEnum.PeriodState periodStatus)
	{
		m_periodGuid = periodGuid;
		m_periodStartDate = periodStartDate;
		m_periodEndDate = periodEndDate;
		m_periodName = periodName;
		m_periodStatus = periodStatus;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "PeriodGuid='{0}'. PeriodStartDate='{1}'. PeriodEndDate='{2}'. PeriodName='{3}'. PeriodStatus='{4}'.", PeriodGuid, PeriodStartDate, PeriodEndDate, PeriodName, PeriodStatus);
	}
}
