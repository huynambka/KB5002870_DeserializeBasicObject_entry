using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportTimesheetProjectAggregationMessage : ReportingBaseMessage
{
	public Guid PeriodUid => m_itemUID;

	internal ReportTimesheetProjectAggregationMessage(Guid periodUid, bool isPartOfRefresh)
		: base(MessageAreaType.Epm, periodUid, isPartOfRefresh)
	{
	}

	public override string ToString()
	{
		return string.Concat("Timesheet Project Aggregation for PeriodUID: '", PeriodUid, "'");
	}
}
