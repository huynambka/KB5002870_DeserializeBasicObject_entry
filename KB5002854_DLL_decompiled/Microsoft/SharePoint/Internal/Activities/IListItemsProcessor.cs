using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Internal.Activities;

public interface IListItemsProcessor
{
	void ProcessListItems(SPWeb m_web, Dictionary<Guid, ExtendedItemProperties> dictExtItemProperties, Action<Dictionary<Guid, bool>> TrimChangeItems);

	void ProcessListItems(SPWeb web, Action<Dictionary<string, bool>> TrimChangeItems, Dictionary<Guid, SPListItem> dictListItem, string viewFieldsItem = null);

	void AddToListItemIdsDict(IListItemRaw itemRaw);

	void AddToListItemDicts(IListItemRaw itemRaw);
}
