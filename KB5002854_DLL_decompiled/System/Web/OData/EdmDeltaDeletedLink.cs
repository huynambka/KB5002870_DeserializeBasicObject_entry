using Microsoft.OData.Edm;

namespace System.Web.OData;

[NonValidatingParameterBinding]
public class EdmDeltaDeletedLink : EdmEntityObject, IEdmDeltaDeletedLink, IEdmDeltaLinkBase, IEdmChangedObject, IEdmStructuredObject, IEdmObject
{
	private Uri _source;

	private Uri _target;

	private string _relationship;

	private EdmDeltaType _edmType;

	public Uri Source
	{
		get
		{
			return _source;
		}
		set
		{
			_source = value;
		}
	}

	public Uri Target
	{
		get
		{
			return _target;
		}
		set
		{
			_target = value;
		}
	}

	public string Relationship
	{
		get
		{
			return _relationship;
		}
		set
		{
			_relationship = value;
		}
	}

	public EdmDeltaEntityKind DeltaKind => _edmType.DeltaKind;

	public EdmDeltaDeletedLink(IEdmEntityType entityType)
		: this(entityType, isNullable: false)
	{
	}

	public EdmDeltaDeletedLink(IEdmEntityTypeReference entityTypeReference)
		: this(ExtensionMethods.EntityDefinition(entityTypeReference), ((IEdmTypeReference)entityTypeReference).IsNullable)
	{
	}

	public EdmDeltaDeletedLink(IEdmEntityType entityType, bool isNullable)
		: base(entityType, isNullable)
	{
		_edmType = new EdmDeltaType(entityType, EdmDeltaEntityKind.DeletedLinkEntry);
	}
}
