using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public abstract class GridDisplayElementNumber : GridDisplayElement
{
	private decimal value;

	private decimal overrideValue;

	[NonSerialized]
	private FormatType formatType;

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

	[XmlIgnore]
	public FormatType FormatType
	{
		get
		{
			return formatType;
		}
		set
		{
			formatType = value;
		}
	}

	protected GridDisplayElementNumber()
	{
	}

	protected GridDisplayElementNumber(GridDisplayElementNumber template)
		: base(template)
	{
		if (template != null)
		{
			value = template.value;
			overrideValue = template.overrideValue;
		}
	}
}
