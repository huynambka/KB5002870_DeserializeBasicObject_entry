using System.Collections.Generic;
using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal class PropertyCache
{
	private readonly Dictionary<string, PropertySerializationInfo> propertyInfoDictionary = new Dictionary<string, PropertySerializationInfo>();

	public PropertySerializationInfo GetProperty(string name, string uniqueName, IEdmStructuredType owningType)
	{
		if (!propertyInfoDictionary.TryGetValue(uniqueName, out var value))
		{
			WriterValidationUtils.ValidatePropertyName(name);
			value = new PropertySerializationInfo(name, owningType);
			propertyInfoDictionary[uniqueName] = value;
		}
		return value;
	}
}
