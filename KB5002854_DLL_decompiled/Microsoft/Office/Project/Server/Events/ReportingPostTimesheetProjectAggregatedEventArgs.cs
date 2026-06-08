using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPostTimesheetProjectAggregatedEventArgs : PostEventArgs
{
	private Guid m_periodGuid;

	public Guid PeriodGuid => m_periodGuid;

	protected ReportingPostTimesheetProjectAggregatedEventArgs()
	{
	}

	public ReportingPostTimesheetProjectAggregatedEventArgs(Guid periodGuid)
	{
		m_periodGuid = periodGuid;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Period UID: '{0}'", new object[1] { m_periodGuid });
	}
}
