using System;
using System.Globalization;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class DashboardElementSize : ICloneable, IDiffable
{
	private int measurement;

	private SizeType units;

	[XmlAttribute]
	public int Measurement
	{
		get
		{
			return measurement;
		}
		set
		{
			if (SizeType.Percent == units)
			{
				if (0 > value)
				{
					value = 0;
				}
				if (100 < value)
				{
					value = 100;
				}
			}
			else if (SizeType.Absolute == units)
			{
				if (0 > value)
				{
					value = 0;
				}
				if (10000 < value)
				{
					value = 10000;
				}
			}
			measurement = value;
		}
	}

	[XmlAttribute]
	public SizeType Units
	{
		get
		{
			return units;
		}
		set
		{
			units = value;
		}
	}

	public override string ToString()
	{
		string text = "%";
		if (Units == SizeType.Absolute)
		{
			text = "px";
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { Measurement, text });
	}

	public object Clone()
	{
		DashboardElementSize dashboardElementSize = new DashboardElementSize();
		dashboardElementSize.Measurement = Measurement;
		dashboardElementSize.Units = Units;
		return dashboardElementSize;
	}

	public DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is DashboardElementSize dashboardElementSize))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, Helper.GetString("DashboardElementSize_Measurement", Helper.GetCurrentUICulture()), Measurement, dashboardElementSize.Measurement);
		Helper.CheckDiff(diffCollection, Helper.GetString("DashboardElementSize_Units", Helper.GetCurrentUICulture()), Units, dashboardElementSize.Units);
		return diffCollection;
	}

	public bool ValueEquals(DashboardElementSize obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (units == obj.units && measurement == obj.measurement)
		{
			return true;
		}
		return false;
	}
}
