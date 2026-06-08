using System;

namespace Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;

public class TaxonomyProperty
{
	private string propertyName;

	private object propertyValue;

	private string propertyCulture;

	private Guid propertyPropsetGuid;

	public string PropertyName
	{
		get
		{
			return propertyName;
		}
		set
		{
			propertyName = value;
		}
	}

	public object PropertyValue
	{
		get
		{
			return propertyValue;
		}
		set
		{
			propertyValue = value;
		}
	}

	public string PropertyCulture
	{
		get
		{
			return propertyCulture;
		}
		set
		{
			propertyCulture = value;
		}
	}

	public Guid PropertyPropsetGuid
	{
		get
		{
			return propertyPropsetGuid;
		}
		set
		{
			propertyPropsetGuid = value;
		}
	}

	internal TaxonomyProperty(string name, string value, Guid propSetGuid)
	{
		propertyName = name;
		propertyValue = value;
		propertyPropsetGuid = propSetGuid;
	}
}
