using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.OlapReportViews;

[Serializable]
[XmlType(TypeName = "Parameter")]
public class OlapQueryParameter
{
	private string name;

	private string defaultValue;

	private string selectedValue;

	[XmlAttribute]
	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	[XmlElement]
	public string DefaultValue
	{
		get
		{
			return defaultValue;
		}
		set
		{
			defaultValue = value;
		}
	}

	[XmlIgnore]
	public string Value
	{
		get
		{
			if (selectedValue == null)
			{
				return DefaultValue;
			}
			return selectedValue;
		}
		set
		{
			selectedValue = value;
		}
	}

	protected virtual void CopyFrom(OlapQueryParameter element)
	{
		Name = element.Name;
		DefaultValue = element.DefaultValue;
	}

	public virtual object Clone()
	{
		OlapQueryParameter olapQueryParameter = new OlapQueryParameter();
		olapQueryParameter.CopyFrom(this);
		return olapQueryParameter;
	}
}
