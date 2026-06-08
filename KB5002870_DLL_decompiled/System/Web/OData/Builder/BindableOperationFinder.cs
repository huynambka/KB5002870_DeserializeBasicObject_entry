using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm;

namespace System.Web.OData.Builder;

internal class BindableOperationFinder
{
	private Dictionary<IEdmEntityType, List<IEdmOperation>> _map = new Dictionary<IEdmEntityType, List<IEdmOperation>>();

	private Dictionary<IEdmEntityType, List<IEdmOperation>> _collectionMap = new Dictionary<IEdmEntityType, List<IEdmOperation>>();

	public BindableOperationFinder(IEdmModel model)
	{
		IEnumerable<IGrouping<IEdmType, IEdmOperation>> enumerable = from op in model.SchemaElements.OfType<IEdmOperation>()
			where op.IsBound && ((int)ExtensionMethods.TypeKind(op.Parameters.First().Type) == 2 || (int)ExtensionMethods.TypeKind(op.Parameters.First().Type) == 4)
			group op by op.Parameters.First().Type.Definition;
		foreach (IGrouping<IEdmType, IEdmOperation> item in enumerable)
		{
			IEdmType key = item.Key;
			IEdmEntityType val = (IEdmEntityType)(object)((key is IEdmEntityType) ? key : null);
			if (val != null)
			{
				_map[val] = item.ToList();
			}
			IEdmType key2 = item.Key;
			IEdmCollectionType val2 = (IEdmCollectionType)(object)((key2 is IEdmCollectionType) ? key2 : null);
			if (val2 == null)
			{
				continue;
			}
			IEdmType definition = val2.ElementType.Definition;
			IEdmEntityType val3 = (IEdmEntityType)(object)((definition is IEdmEntityType) ? definition : null);
			if (val3 != null)
			{
				if (_collectionMap.TryGetValue(val3, out var value))
				{
					value.AddRange(item);
				}
				else
				{
					_collectionMap[val3] = item.ToList();
				}
			}
		}
	}

	public virtual IEnumerable<IEdmOperation> FindOperations(IEdmEntityType entityType)
	{
		return GetTypeHierarchy(entityType).SelectMany(FindDeclaredOperations);
	}

	public virtual IEnumerable<IEdmOperation> FindOperationsBoundToCollection(IEdmEntityType entityType)
	{
		return GetTypeHierarchy(entityType).SelectMany(FindDeclaredOperationsBoundToCollection);
	}

	private static IEnumerable<IEdmEntityType> GetTypeHierarchy(IEdmEntityType entityType)
	{
		for (IEdmEntityType current = entityType; current != null; current = ExtensionMethods.BaseEntityType(current))
		{
			yield return current;
		}
	}

	private IEnumerable<IEdmOperation> FindDeclaredOperations(IEdmEntityType entityType)
	{
		if (_map.TryGetValue(entityType, out var value))
		{
			return value;
		}
		return (IEnumerable<IEdmOperation>)Enumerable.Empty<IEdmFunction>();
	}

	private IEnumerable<IEdmOperation> FindDeclaredOperationsBoundToCollection(IEdmEntityType entityType)
	{
		if (_collectionMap.TryGetValue(entityType, out var value))
		{
			return value;
		}
		return (IEnumerable<IEdmOperation>)Enumerable.Empty<IEdmFunction>();
	}
}
