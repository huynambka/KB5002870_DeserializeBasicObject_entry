using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter.Serialization;

internal class TypedEdmEntityObject : TypedEdmStructuredObject, IEdmEntityObject, IEdmStructuredObject, IEdmObject
{
	public TypedEdmEntityObject(object instance, IEdmEntityTypeReference edmType, IEdmModel edmModel)
		: base(instance, (IEdmStructuredTypeReference)(object)edmType, edmModel)
	{
	}
}
