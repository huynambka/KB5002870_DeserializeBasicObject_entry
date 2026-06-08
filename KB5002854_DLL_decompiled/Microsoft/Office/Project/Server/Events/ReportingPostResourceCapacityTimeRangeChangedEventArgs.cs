using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPostResourceCapacityTimeRangeChangedEventArgs : PostEventArgs
{
	private DateTime m_timeRangeStartBefore;

	private DateTime m_timeRangeEndBefore;

	private DateTime m_timeRangeStartAfter;

	private DateTime m_timeRangeEndAfter;

	private bool m_forceFullSync;

	public DateTime TimeRangeStartBefore => m_timeRangeStartBefore;

	public DateTime TimeRangeEndBefore => m_timeRangeEndBefore;

	public DateTime TimeRangeStartAfter => m_timeRangeStartAfter;

	public DateTime TimeRangeEndAfter => m_timeRangeEndAfter;

	public bool ForceFullSync => m_forceFullSync;

	protected ReportingPostResourceCapacityTimeRangeChangedEventArgs()
	{
	}

	public ReportingPostResourceCapacityTimeRangeChangedEventArgs(DateTime timeRangeStartBefore, DateTime timeRangeEndBefore, DateTime timeRangeStartAfter, DateTime timeRangeEndAfter, bool forceFullSync)
	{
		m_timeRangeStartBefore = timeRangeStartBefore;
		m_timeRangeEndBefore = timeRangeEndBefore;
		m_timeRangeStartAfter = timeRangeStartAfter;
		m_timeRangeEndAfter = timeRangeEndAfter;
		m_forceFullSync = forceFullSync;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "StartBefore = {0}. EndBefore = {1}. StartAfter = {2}. EndAfter = {3}. ForceFullSync = {4}.", m_timeRangeStartBefore, m_timeRangeEndBefore, m_timeRangeStartAfter, m_timeRangeEndAfter, m_forceFullSync);
	}
}
