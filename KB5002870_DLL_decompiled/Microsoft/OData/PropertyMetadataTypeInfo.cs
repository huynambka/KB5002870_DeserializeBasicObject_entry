using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal class PropertyMetadataTypeInfo
{
	public string PropertyName { get; private set; }

	public IEdmProperty EdmProperty { get; private set; }

	public bool IsOpenProperty { get; private set; }

	public bool IsUndeclaredProperty { get; private set; }

	public IEdmStructuredType OwningType { get; private set; }

	public IEdmTypeReference TypeReference { get; private set; }

	public string FullName { get; private set; }

	public PropertyMetadataTypeInfo(string name, IEdmStructuredType owningType)
	{
		PropertyName = name;
		OwningType = owningType;
		EdmProperty = ((owningType == null) ? null : owningType.FindProperty(name));
		IsUndeclaredProperty = EdmProperty == null;
		IsOpenProperty = owningType != null && owningType.IsOpen && IsUndeclaredProperty;
		TypeReference = (IsUndeclaredProperty ? null : EdmProperty.Type);
		FullName = ((TypeReference == null) ? null : ExtensionMethods.FullTypeName(EdmTypeSemantics.AsActualType(TypeReference.Definition)));
	}
}
