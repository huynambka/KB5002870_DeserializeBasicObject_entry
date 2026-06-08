using System.Collections.Generic;
using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal class PropertyCacheHandler
{
	private readonly Stack<PropertyCache> cacheStack = new Stack<PropertyCache>();

	private readonly Stack<int> scopeLevelStack = new Stack<int>();

	private readonly Dictionary<IEdmStructuredType, PropertyCache> cacheDictionary = new Dictionary<IEdmStructuredType, PropertyCache>();

	private PropertyCache currentPropertyCache;

	private int resourceSetScopeLevel;

	private int currentResourceScopeLevel;

	public PropertySerializationInfo GetProperty(string name, IEdmStructuredType owningType)
	{
		string uniqueName = ((currentResourceScopeLevel != resourceSetScopeLevel + 1) ? (name + (currentResourceScopeLevel - resourceSetScopeLevel)) : name);
		return currentPropertyCache.GetProperty(name, uniqueName, owningType);
	}

	public void SetCurrentResourceScopeLevel(int level)
	{
		currentResourceScopeLevel = level;
	}

	public void EnterResourceSetScope(IEdmStructuredType resourceType, int scopeLevel)
	{
		PropertyCache value;
		if (resourceType != null)
		{
			if (!cacheDictionary.TryGetValue(resourceType, out value))
			{
				value = new PropertyCache();
				cacheDictionary[resourceType] = value;
			}
		}
		else
		{
			value = new PropertyCache();
		}
		cacheStack.Push(currentPropertyCache);
		currentPropertyCache = value;
		scopeLevelStack.Push(resourceSetScopeLevel);
		resourceSetScopeLevel = scopeLevel;
	}

	public void LeaveResourceSetScope()
	{
		resourceSetScopeLevel = scopeLevelStack.Pop();
		currentPropertyCache = cacheStack.Pop();
	}

	public bool InResourceSetScope()
	{
		return resourceSetScopeLevel > 0;
	}
}
