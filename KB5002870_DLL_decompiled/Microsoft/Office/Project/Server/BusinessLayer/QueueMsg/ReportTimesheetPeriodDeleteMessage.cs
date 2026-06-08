using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportTimesheetPeriodDeleteMessage
{
	private Guid m_periodUid;

	public Guid PeriodUid => m_periodUid;

	public ReportTimesheetPeriodDeleteMessage(Guid periodUid)
	{
		m_periodUid = periodUid;
	}

	public override string ToString()
	{
		return string.Concat("PeriodUid='", PeriodUid, "'");
	}
}
