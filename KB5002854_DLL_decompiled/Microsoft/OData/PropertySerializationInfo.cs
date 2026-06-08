using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal class PropertySerializationInfo
{
	private bool isTopLevel;

	public string PropertyName { get; private set; }

	public PropertyValueTypeInfo ValueType { get; set; }

	public PropertyMetadataTypeInfo MetadataType { get; private set; }

	public string TypeNameToWrite { get; set; }

	public string WireName { get; private set; }

	public bool IsTopLevel
	{
		get
		{
			return isTopLevel;
		}
		set
		{
			isTopLevel = value;
			WireName = (isTopLevel ? "value" : PropertyName);
		}
	}

	public PropertySerializationInfo(string name, IEdmStructuredType owningType)
	{
		PropertyName = name;
		IsTopLevel = false;
		MetadataType = new PropertyMetadataTypeInfo(name, owningType);
	}
}
