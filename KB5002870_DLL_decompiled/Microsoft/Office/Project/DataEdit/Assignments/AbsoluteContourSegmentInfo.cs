using System;
using System.Globalization;

namespace Microsoft.Office.Project.DataEdit.Assignments;

internal struct AbsoluteContourSegmentInfo
{
	private DateTime m_start;

	private DateTime m_finish;

	private double m_work;

	public DateTime Start => m_start;

	public DateTime Finish => m_finish;

	public double Work => m_work;

	public int Duration => (int)(Finish.Subtract(Start).TotalMinutes * 10.0);

	public double Rate
	{
		get
		{
			int duration = Duration;
			if (duration <= 0)
			{
				return 0.0;
			}
			return Work / (double)Duration;
		}
	}

	public AbsoluteContourSegmentInfo(DateTime Start, DateTime Finish, double Work)
	{
		m_start = Start;
		m_finish = Finish;
		m_work = Work;
	}

	public void Cut(int durToRemove)
	{
		double num = (double)durToRemove * Rate;
		m_work -= num;
		m_start = m_start.AddMinutes(1.0 * (double)durToRemove / 10.0);
		if (m_work < 0.0 || double.IsNaN(m_work) || double.IsInfinity(m_work))
		{
			m_work = 0.0;
		}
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
		return string.Format(CultureInfo.InvariantCulture, "{0} - {1} / {2}", new object[3] { Start, Finish, Work });
	}
}
