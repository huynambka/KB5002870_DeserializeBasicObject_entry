using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter.Serialization;

internal class TypedEdmComplexObject : TypedEdmStructuredObject, IEdmComplexObject, IEdmStructuredObject, IEdmObject
{
	public TypedEdmComplexObject(object instance, IEdmComplexTypeReference edmType, IEdmModel edmModel)
		: base(instance, (IEdmStructuredTypeReference)(object)edmType, edmModel)
	{
	}
}
