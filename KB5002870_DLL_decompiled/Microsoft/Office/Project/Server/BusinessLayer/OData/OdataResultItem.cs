using System.Collections.Generic;
using System.Data.Services.Providers;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class OdataResultItem
{
	private Dictionary<string, object> propertyValues;

	public ResourceType EntityType { get; private set; }

	public object this[string propertyName]
	{
		get
		{
			if (!propertyValues.TryGetValue(propertyName, out var value))
			{
				return null;
			}
			return value;
		}
		set
		{
			propertyValues[propertyName] = value;
		}
	}

	public Dictionary<string, ISet<string>> MultiValuedPropertyValues { get; private set; }

	public OdataResultItem(ResourceType metadataRepresentation)
	{
		propertyValues = new Dictionary<string, object>();
		EntityType = metadataRepresentation;
		MultiValuedPropertyValues = new Dictionary<string, ISet<string>>();
	}

	public static OdataResultItem GetInstance(ResourceType entityType)
	{
		return new OdataResultItem(entityType);
	}
}
