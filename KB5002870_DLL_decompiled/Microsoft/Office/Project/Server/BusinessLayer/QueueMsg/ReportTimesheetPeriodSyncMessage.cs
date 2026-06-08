using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportTimesheetPeriodSyncMessage
{
	private Guid m_periodUid;

	private DateTime m_periodStartDate;

	private DateTime m_periodEndDate;

	private string m_periodName;

	private TimesheetEnum.PeriodState m_periodStatus;

	public Guid PeriodUid => m_periodUid;

	public DateTime PeriodStartDate => m_periodStartDate;

	public DateTime PeriodEndDate => m_periodEndDate;

	public string PeriodName => m_periodName;

	public TimesheetEnum.PeriodState PeriodStatus => m_periodStatus;

	public ReportTimesheetPeriodSyncMessage(Guid periodUid, DateTime periodStartDate, DateTime periodEndDate, string periodName, TimesheetEnum.PeriodState periodStatus)
	{
		m_periodUid = periodUid;
		m_periodStartDate = periodStartDate;
		m_periodEndDate = periodEndDate;
		m_periodName = periodName;
		m_periodStatus = periodStatus;
	}

	public override string ToString()
	{
		return string.Concat("PeriodUid='", PeriodUid, "'. PeriodStartDate='", PeriodStartDate, "'. PeriodEndDate='", PeriodEndDate, "'. PeriodStatus='", PeriodStatus, "'");
	}
}
