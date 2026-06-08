using System.Collections.Generic;

namespace Microsoft.SharePoint.Linq;

internal interface IBaseLookupList
{
	bool RemoveUntypedItem(object item, bool fireEvents);

	IEnumerable<object> GetUntypedItems();

	void SetUntypedItems(IEnumerable<object> items, bool fireEvents);

	void AddUntypedItem(object item, bool fireEvents);
}
