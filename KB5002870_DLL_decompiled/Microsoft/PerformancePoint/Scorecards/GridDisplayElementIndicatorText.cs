using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridDisplayElementIndicatorText : GridDisplayElementText
{
	private RepositoryLocation indicatorLocation;

	private int indicatorBand;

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

	public GridDisplayElementIndicatorText()
	{
	}

	public GridDisplayElementIndicatorText(GridDisplayElementIndicatorText template)
		: base(template)
	{
		if (template != null)
		{
			indicatorBand = template.indicatorBand;
			indicatorLocation = template.indicatorLocation;
		}
	}
}
