using Microsoft.OData;
using Microsoft.OData.Edm;

namespace System.Web.OData;

[NonValidatingParameterBinding]
public class EdmDeltaDeletedEntityObject : EdmEntityObject, IEdmDeltaDeletedEntityObject, IEdmChangedObject, IEdmStructuredObject, IEdmObject
{
	private string _id;

	private DeltaDeletedEntryReason _reason;

	private EdmDeltaType _edmType;

	public string Id
	{
		get
		{
			return _id;
		}
		set
		{
			_id = value;
		}
	}

	public DeltaDeletedEntryReason Reason
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _reason;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_reason = value;
		}
	}

	public EdmDeltaEntityKind DeltaKind => _edmType.DeltaKind;

	public EdmDeltaDeletedEntityObject(IEdmEntityType entityType)
		: this(entityType, isNullable: false)
	{
	}

	public EdmDeltaDeletedEntityObject(IEdmEntityTypeReference entityTypeReference)
		: this(ExtensionMethods.EntityDefinition(entityTypeReference), ((IEdmTypeReference)entityTypeReference).IsNullable)
	{
	}

	public EdmDeltaDeletedEntityObject(IEdmEntityType entityType, bool isNullable)
		: base(entityType, isNullable)
	{
		_edmType = new EdmDeltaType(entityType, EdmDeltaEntityKind.DeletedEntry);
	}
}
