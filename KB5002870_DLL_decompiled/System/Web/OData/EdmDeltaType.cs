using System.Web.Http;
using Microsoft.OData.Edm;

namespace System.Web.OData;

internal class EdmDeltaType : IEdmType, IEdmElement
{
	private IEdmEntityType _entityType;

	private EdmDeltaEntityKind _deltaKind;

	public EdmTypeKind TypeKind => (EdmTypeKind)2;

	public IEdmEntityType EntityType => _entityType;

	public EdmDeltaEntityKind DeltaKind => _deltaKind;

	internal EdmDeltaType(IEdmEntityType entityType, EdmDeltaEntityKind deltaKind)
	{
		if (entityType == null)
		{
			throw Error.ArgumentNull("entityType");
		}
		_entityType = entityType;
		_deltaKind = deltaKind;
	}
}
