using System;

namespace Microsoft.Office.Project.DataEdit.Engagements;

internal struct EngagementSegment : ICloneable
{
	private DateTime m_start;

	private DateTime m_finish;

	private double m_units;

	private double m_work;

	public DateTime Start => m_start;

	public DateTime Finish => m_finish;

	public double Units => m_units;

	public double Work => m_work;

	public EngagementSegment(DateTime start, DateTime finish, double units, double work)
	{
		m_start = start;
		m_finish = finish;
		m_units = units;
		m_work = work;
	}

	public object Clone()
	{
		EngagementSegment engagementSegment = new EngagementSegment(m_start, m_finish, m_units, m_work);
		return engagementSegment;
	}
}
