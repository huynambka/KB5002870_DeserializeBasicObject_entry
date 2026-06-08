using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPostTimesheetPeriodDeletedEventArgs : PostEventArgs
{
	private Guid m_periodGuid;

	public Guid PeriodGuid => m_periodGuid;

	protected ReportingPostTimesheetPeriodDeletedEventArgs()
	{
	}

	public ReportingPostTimesheetPeriodDeletedEventArgs(Guid periodGuid)
	{
		m_periodGuid = periodGuid;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "PeriodGuid='{0}'.", new object[1] { PeriodGuid });
	}
}
