using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Generic;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "2D685E53-7F47-4a60-82F6-22C92177BE4E", CollectionChildItemType = typeof(ChangedItem), ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ChangedItemCollection : GenericCollection<ChangedItem>
{
	private ChangedItemCollection()
	{
	}

	internal ChangedItemCollection(Collection<ChangedItem> collection)
		: base(collection)
	{
	}

	internal static ChangedItemCollection CreateCollection(List<ChangedItem> itemList)
	{
		CommonUtilities.ConfirmNotNull(itemList, "itemList");
		Collection<ChangedItem> collection = new Collection<ChangedItem>();
		foreach (ChangedItem item in itemList)
		{
			collection.Add(item);
		}
		return new ChangedItemCollection(collection);
	}
}
