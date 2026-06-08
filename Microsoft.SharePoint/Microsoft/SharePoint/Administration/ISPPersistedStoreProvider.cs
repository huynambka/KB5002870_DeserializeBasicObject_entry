using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000640 RID: 1600
	internal interface ISPPersistedStoreProvider
	{
		// Token: 0x06003F32 RID: 16178
		SPPersistedObject GetParent(SPPersistedObject persistedObject);

		// Token: 0x06003F33 RID: 16179
		SPPersistedObject GetObject(Guid id);

		// Token: 0x06003F34 RID: 16180
		SPPersistedObject GetObject(string name, Guid parentId, Type type);

		// Token: 0x06003F35 RID: 16181
		long PutObject(SPPersistedObject persistedObject, bool ensure);

		// Token: 0x06003F36 RID: 16182
		object CloneObject(SPPersistedObject persistedObject);

		// Token: 0x06003F37 RID: 16183
		void DeleteObject(SPPersistedObject persistedObject);

		// Token: 0x06003F38 RID: 16184
		void InvalidateCache(SPPersistedObject persistedObject);

		// Token: 0x06003F39 RID: 16185
		void InvalidateCollectionCache(Guid objectId, Type objectType, SPPersistedObjectChangeEvent changeType);

		// Token: 0x06003F3A RID: 16186
		ICollection<Guid> GetBackingList<U>(SPPersistedObjectCollection<U> persistedCollection) where U : SPPersistedObject;

		// Token: 0x06003F3B RID: 16187
		bool DoesCurrentUserHaveWritePermission(SPPersistedObject persistedObject);

		// Token: 0x17001171 RID: 4465
		// (get) Token: 0x06003F3C RID: 16188
		SPFarm Farm { get; }

		// Token: 0x17001172 RID: 4466
		// (get) Token: 0x06003F3D RID: 16189
		SPConfigurationDatabase ConfigurationDatabase { get; }

		// Token: 0x17001173 RID: 4467
		// (get) Token: 0x06003F3E RID: 16190
		string Name { get; }
	}
}
