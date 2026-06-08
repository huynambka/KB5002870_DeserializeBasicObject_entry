using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Internal.Activities
{
	// Token: 0x0200025C RID: 604
	public interface IListItemsProcessor
	{
		// Token: 0x06001EE2 RID: 7906
		void ProcessListItems(SPWeb m_web, Dictionary<Guid, ExtendedItemProperties> dictExtItemProperties, Action<Dictionary<Guid, bool>> TrimChangeItems);

		// Token: 0x06001EE3 RID: 7907
		void ProcessListItems(SPWeb web, Action<Dictionary<string, bool>> TrimChangeItems, Dictionary<Guid, SPListItem> dictListItem, string viewFieldsItem = null);

		// Token: 0x06001EE4 RID: 7908
		void AddToListItemIdsDict(IListItemRaw itemRaw);

		// Token: 0x06001EE5 RID: 7909
		void AddToListItemDicts(IListItemRaw itemRaw);
	}
}
