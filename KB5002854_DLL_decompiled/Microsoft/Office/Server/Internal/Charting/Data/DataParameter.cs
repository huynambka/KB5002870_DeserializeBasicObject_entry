using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Internal.Charting.Data;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[Serializable]
public class DataParameter
{
	private string name;

	private TypeCode type;

	private string defaultValue;

	private object dataParametervalue;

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

	[XmlAttribute]
	public TypeCode Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	[XmlAttribute]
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

	[XmlElement]
	public object Value
	{
		get
		{
			return dataParametervalue;
		}
		set
		{
			dataParametervalue = value;
		}
	}

	[XmlIgnore]
	public object ValueOrDefaultValue
	{
		get
		{
			if (dataParametervalue != null)
			{
				return dataParametervalue;
			}
			if (type == TypeCode.Empty)
			{
				return null;
			}
			return Convert.ChangeType(defaultValue, type, CultureInfo.InvariantCulture);
		}
	}
}
