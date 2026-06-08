using Microsoft.OData.Edm;

namespace System.Web.OData;

[NonValidatingParameterBinding]
public class EdmEntityObject : EdmStructuredObject, IEdmEntityObject, IEdmStructuredObject, IEdmObject
{
	public EdmEntityObject(IEdmEntityType edmType)
		: this(edmType, isNullable: false)
	{
	}

	public EdmEntityObject(IEdmEntityTypeReference edmType)
		: this(ExtensionMethods.EntityDefinition(edmType), ((IEdmTypeReference)edmType).IsNullable)
	{
	}

	public EdmEntityObject(IEdmEntityType edmType, bool isNullable)
		: base((IEdmStructuredType)(object)edmType, isNullable)
	{
	}
}
