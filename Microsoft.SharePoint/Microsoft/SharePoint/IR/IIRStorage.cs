using System;
using System.Collections.ObjectModel;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BCB RID: 7115
	internal interface IIRStorage<T> where T : IIRStorageEntity
	{
		// Token: 0x06011A24 RID: 72228
		bool Exists(string itemId);

		// Token: 0x06011A25 RID: 72229
		T CreateItem(T storageItem);

		// Token: 0x06011A26 RID: 72230
		T ReadItem(Guid itemId);

		// Token: 0x06011A27 RID: 72231
		Collection<T> ReadItems(int skip, int limit, string sortFieldName, bool isAscendingSort, bool isHidden, bool allowExternal, bool allowInaccessible);

		// Token: 0x06011A28 RID: 72232
		Collection<T> ReadItems(string pagingInfo, int limit, string sortFieldName, bool isAscendingSort, bool isHidden, bool allowExternal = false, bool allowInaccessible = false);

		// Token: 0x06011A29 RID: 72233
		T UpdateItem(T storageItem);

		// Token: 0x06011A2A RID: 72234
		T Upsert(T storageItem);

		// Token: 0x06011A2B RID: 72235
		void DeleteItem(Guid itemId);
	}
}
