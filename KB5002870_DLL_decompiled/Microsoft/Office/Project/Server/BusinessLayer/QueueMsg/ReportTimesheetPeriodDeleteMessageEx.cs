using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportTimesheetPeriodDeleteMessageEx : ReportingBaseMessage
{
	public Guid PeriodUID => m_itemUID;

	public ReportTimesheetPeriodDeleteMessageEx(Guid periodUid, bool isPartOfRefresh)
		: base(MessageAreaType.Timesheet, periodUid, isPartOfRefresh)
	{
	}

	public override string ToString()
	{
		return string.Concat("PeriodUID='", PeriodUID, "'");
	}
}
