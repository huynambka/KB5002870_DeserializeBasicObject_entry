using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridDisplayElementIndicator : GridDisplayElement
{
	private RepositoryLocation indicatorLocation = new RepositoryLocation();

	private int indicatorBand = -1;

	[XmlElement]
	public RepositoryLocation IndicatorLocation
	{
		get
		{
			return indicatorLocation;
		}
		set
		{
			indicatorLocation = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	[XmlAttribute]
	public int IndicatorBand
	{
		get
		{
			return indicatorBand;
		}
		set
		{
			indicatorBand = value;
		}
	}

	public GridDisplayElementIndicator()
	{
	}

	public GridDisplayElementIndicator(GridDisplayElementIndicator template)
		: base(template)
	{
		if (template != null)
		{
			indicatorBand = template.indicatorBand;
			indicatorLocation = template.indicatorLocation;
		}
	}
}
