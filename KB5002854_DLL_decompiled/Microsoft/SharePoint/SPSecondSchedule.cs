using System;
using System.Globalization;

namespace Microsoft.SharePoint;

internal class SPSecondSchedule : SPSchedule
{
	private int m_lSecondInterval;

	public int Interval
	{
		get
		{
			return m_lSecondInterval;
		}
		set
		{
			if (value < 0 || value > 59)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_lSecondInterval = value;
		}
	}

	public SPSecondSchedule()
	{
		m_lSecondInterval = 15;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "every {0} seconds", new object[1] { m_lSecondInterval });
	}
}
