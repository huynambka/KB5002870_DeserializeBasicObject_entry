using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportTimesheetPeriodSyncMessageEx : ReportingBaseMessage
{
	private DateTime StartDate;

	private DateTime EndDate;

	private string PerName;

	private TimesheetEnum.PeriodState State;

	public Guid PeriodUID => m_itemUID;

	public DateTime PeriodStartDate => StartDate;

	public DateTime PeriodEndDate => EndDate;

	public string PeriodName => PerName;

	public TimesheetEnum.PeriodState PeriodStatus => State;

	public ReportTimesheetPeriodSyncMessageEx(Guid periodUid, DateTime periodStartDate, DateTime periodEndDate, string periodName, TimesheetEnum.PeriodState periodStatus, bool isPartOfRefresh)
		: base(MessageAreaType.Timesheet, periodUid, isPartOfRefresh)
	{
		StartDate = periodStartDate;
		EndDate = periodEndDate;
		PerName = periodName;
		State = periodStatus;
	}

	public override string ToString()
	{
		return string.Concat("PeriodUid='", PeriodUID, "'. PeriodStartDate='", PeriodStartDate, "'. PeriodEndDate='", PeriodEndDate, "'. PeriodStatus='", PeriodStatus, "'");
	}
}
