using Microsoft.OData.Edm;

namespace System.Web.OData;

[NonValidatingParameterBinding]
public class EdmDeltaEntityObject : EdmEntityObject, IEdmChangedObject, IEdmStructuredObject, IEdmObject
{
	private EdmDeltaType _edmType;

	public EdmDeltaEntityKind DeltaKind => _edmType.DeltaKind;

	public EdmDeltaEntityObject(IEdmEntityType entityType)
		: this(entityType, isNullable: false)
	{
	}

	public EdmDeltaEntityObject(IEdmEntityTypeReference entityTypeReference)
		: this(ExtensionMethods.EntityDefinition(entityTypeReference), ((IEdmTypeReference)entityTypeReference).IsNullable)
	{
	}

	public EdmDeltaEntityObject(IEdmEntityType entityType, bool isNullable)
		: base(entityType, isNullable)
	{
		_edmType = new EdmDeltaType(entityType, EdmDeltaEntityKind.Entry);
	}
}
