using System;
using System.Collections.ObjectModel;

namespace Microsoft.SharePoint.IR;

internal interface IIRStorage<T> where T : IIRStorageEntity
{
	bool Exists(string itemId);

	T CreateItem(T storageItem);

	T ReadItem(Guid itemId);

	Collection<T> ReadItems(int skip, int limit, string sortFieldName, bool isAscendingSort, bool isHidden, bool allowExternal, bool allowInaccessible);

	Collection<T> ReadItems(string pagingInfo, int limit, string sortFieldName, bool isAscendingSort, bool isHidden, bool allowExternal = false, bool allowInaccessible = false);

	T UpdateItem(T storageItem);

	T Upsert(T storageItem);

	void DeleteItem(Guid itemId);
}
