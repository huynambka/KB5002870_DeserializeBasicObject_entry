using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Web.Http;
using Microsoft.OData.Edm;

namespace System.Web.OData;

[NonValidatingParameterBinding]
public class EdmChangedObjectCollection : Collection<IEdmChangedObject>, IEdmObject
{
	private IEdmEntityType _entityType;

	private EdmDeltaCollectionType _edmType;

	private IEdmCollectionTypeReference _edmTypeReference;

	public EdmChangedObjectCollection(IEdmEntityType entityType)
		: base((IList<IEdmChangedObject>)Enumerable.Empty<IEdmChangedObject>().ToList())
	{
		Initialize(entityType);
	}

	public EdmChangedObjectCollection(IEdmEntityType entityType, IList<IEdmChangedObject> changedObjectList)
		: base(changedObjectList)
	{
		Initialize(entityType);
	}

	public IEdmTypeReference GetEdmType()
	{
		return (IEdmTypeReference)(object)_edmTypeReference;
	}

	private void Initialize(IEdmEntityType entityType)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		if (entityType == null)
		{
			throw Error.ArgumentNull("entityType");
		}
		_entityType = entityType;
		_edmType = new EdmDeltaCollectionType((IEdmTypeReference)new EdmEntityTypeReference(_entityType, true));
		_edmTypeReference = (IEdmCollectionTypeReference)new EdmCollectionTypeReference((IEdmCollectionType)(object)_edmType);
	}
}
