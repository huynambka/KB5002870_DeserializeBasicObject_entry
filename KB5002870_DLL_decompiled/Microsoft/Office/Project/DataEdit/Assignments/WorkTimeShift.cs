using System;
using System.Globalization;

namespace Microsoft.Office.Project.DataEdit.Assignments;

internal class WorkTimeShift
{
	private DateTime m_start;

	private DateTime m_finish;

	public DateTime Start => m_start;

	public DateTime Finish => m_finish;

	public int Duration => (int)(Finish.Subtract(Start).TotalMinutes * 10.0);

	public WorkTimeShift(DateTime Start, DateTime Finish)
	{
		m_start = Start;
		m_finish = Finish;
	}

	public void Cut(int durationToRemove)
	{
		m_start = m_start.AddMinutes(1.0 * (double)durationToRemove / 10.0);
	}

	public void NormalizeSeconds(int secondsPerUnit)
	{
		if (m_start.Second % secondsPerUnit != 0)
		{
			m_start = new DateTime(m_start.Year, m_start.Month, m_start.Day, m_start.Hour, m_start.Minute, m_start.Second / secondsPerUnit * secondsPerUnit);
		}
		if (m_finish.Second % secondsPerUnit != 0)
		{
			m_finish = new DateTime(m_finish.Year, m_finish.Month, m_finish.Day, m_finish.Hour, m_finish.Minute, m_finish.Second / secondsPerUnit * secondsPerUnit);
		}
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0} - {1}", new object[2] { Start, Finish });
	}
}
