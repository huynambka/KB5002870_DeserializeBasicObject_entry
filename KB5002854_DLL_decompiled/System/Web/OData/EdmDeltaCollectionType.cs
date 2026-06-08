using System.Web.Http;
using Microsoft.OData.Edm;

namespace System.Web.OData;

internal class EdmDeltaCollectionType : IEdmCollectionType, IEdmType, IEdmElement
{
	private IEdmTypeReference _entityTypeReference;

	public EdmTypeKind TypeKind => (EdmTypeKind)4;

	public IEdmTypeReference ElementType => _entityTypeReference;

	internal EdmDeltaCollectionType(IEdmTypeReference entityTypeReference)
	{
		if (entityTypeReference == null)
		{
			throw Error.ArgumentNull("entityTypeReference");
		}
		_entityTypeReference = entityTypeReference;
	}
}
