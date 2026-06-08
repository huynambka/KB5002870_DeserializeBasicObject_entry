using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal interface ISPPersistedStoreProvider
{
	SPFarm Farm { get; }

	SPConfigurationDatabase ConfigurationDatabase { get; }

	string Name { get; }

	SPPersistedObject GetParent(SPPersistedObject persistedObject);

	SPPersistedObject GetObject(Guid id);

	SPPersistedObject GetObject(string name, Guid parentId, Type type);

	long PutObject(SPPersistedObject persistedObject, bool ensure);

	object CloneObject(SPPersistedObject persistedObject);

	void DeleteObject(SPPersistedObject persistedObject);

	void InvalidateCache(SPPersistedObject persistedObject);

	void InvalidateCollectionCache(Guid objectId, Type objectType, SPPersistedObjectChangeEvent changeType);

	ICollection<Guid> GetBackingList<U>(SPPersistedObjectCollection<U> persistedCollection) where U : SPPersistedObject;

	bool DoesCurrentUserHaveWritePermission(SPPersistedObject persistedObject);
}
