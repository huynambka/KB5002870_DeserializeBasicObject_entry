using Microsoft.OData.Edm;

namespace System.Web.OData;

[NonValidatingParameterBinding]
public class EdmComplexObject : EdmStructuredObject, IEdmComplexObject, IEdmStructuredObject, IEdmObject
{
	public EdmComplexObject(IEdmComplexType edmType)
		: this(edmType, isNullable: false)
	{
	}

	public EdmComplexObject(IEdmComplexTypeReference edmType)
		: this(ExtensionMethods.ComplexDefinition(edmType), ((IEdmTypeReference)edmType).IsNullable)
	{
	}

	public EdmComplexObject(IEdmComplexType edmType, bool isNullable)
		: base((IEdmStructuredType)(object)edmType, isNullable)
	{
	}
}
