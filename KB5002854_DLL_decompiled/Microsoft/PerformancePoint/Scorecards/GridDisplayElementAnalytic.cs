using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridDisplayElementAnalytic : GridDisplayElementText
{
	private decimal value;

	private decimal overrideValue;

	private string description = string.Empty;

	[XmlAttribute]
	public decimal Value
	{
		get
		{
			return value;
		}
		set
		{
			this.value = value;
		}
	}

	[XmlAttribute]
	public decimal OverrideValue
	{
		get
		{
			return overrideValue;
		}
		set
		{
			overrideValue = value;
		}
	}

	[XmlElement]
	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	public GridDisplayElementAnalytic()
	{
	}

	public GridDisplayElementAnalytic(GridDisplayElementAnalytic template)
		: base(template)
	{
		if (template != null)
		{
			value = template.value;
			overrideValue = template.overrideValue;
			description = template.description;
		}
	}
}
