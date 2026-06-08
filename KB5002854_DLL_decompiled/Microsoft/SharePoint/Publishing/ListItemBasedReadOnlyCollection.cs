using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class ListItemBasedReadOnlyCollection<T> : CollectionBase<T> where T : ListItemWrapper
{
	private SPListItemCollection listItemCollection;

	internal SPListItemCollection ListItemCollection => listItemCollection;

	internal ListItemBasedReadOnlyCollection(SPListItemCollection listItemCollection)
		: base((SPBaseCollection)(object)listItemCollection)
	{
		this.listItemCollection = listItemCollection;
	}

	internal override T GetItem(int index)
	{
		ValidateIndex(index);
		return CreateItemInstance(listItemCollection[index]);
	}

	internal virtual void InternalDelete(int index)
	{
		ValidateIndex(index);
		listItemCollection.Delete(index);
		MarkAsModified();
	}

	internal virtual void InternalDeleteById(int id)
	{
		listItemCollection.DeleteItemById(id);
		MarkAsModified();
	}

	public void CopyTo(SPListItem[] listItems, int index)
	{
		CopyTo((Array)listItems, index);
	}
}
