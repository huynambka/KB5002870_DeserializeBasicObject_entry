using System;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("5FB65586-3697-4555-93C6-444F1C5F8A06")]
public sealed class ReportParameter : ICloneable
{
	internal ReportParameterCollection owningCollection;

	private string name;

	private string theValue;

	[XmlElement(IsNullable = false)]
	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (name != value)
			{
				if (owningCollection != null)
				{
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("Name", typeof(ReportParameter).Name));
				}
				name = Utils.Trim(value);
			}
		}
	}

	[XmlElement(IsNullable = false)]
	public string Value
	{
		get
		{
			return theValue;
		}
		set
		{
			theValue = value;
		}
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public ReportParameter()
	{
	}

	public ReportParameter(string name, string value)
	{
		Name = name;
		Value = value;
	}

	public ReportParameter CopyTo(ReportParameter obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (obj == this)
		{
			throw new InvalidOperationException(SR.Copy_DestinationIsSelf);
		}
		obj.Name = Name;
		obj.Value = Value;
		return obj;
	}

	public ReportParameter Clone()
	{
		return CopyTo(new ReportParameter());
	}
}
