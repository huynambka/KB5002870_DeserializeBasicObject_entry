using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class QueryBasedCollection<T> : CollectionBase<T> where T : class
{
	private Dictionary<int, T> returnedObjects = new Dictionary<int, T>();

	private bool isQueryInUtc;

	private SPQuery internalQuery;

	private SPList internalList;

	public uint RowLimit
	{
		get
		{
			uint result = 0u;
			if (internalQuery != null)
			{
				result = internalQuery.RowLimit;
			}
			return result;
		}
	}

	internal SPListItemCollection ListItemCollection
	{
		get
		{
			SPBaseCollection internalCollection = base.InternalCollection;
			return (SPListItemCollection)(object)((internalCollection is SPListItemCollection) ? internalCollection : null);
		}
	}

	internal SPList List => internalList;

	public T this[Guid uniqueId]
	{
		get
		{
			if (uniqueId.Equals(Guid.Empty))
			{
				throw new ArgumentNullException("uniqueId");
			}
			return EnsureItemIsUnique(ListItemCollection[uniqueId]);
		}
	}

	public T this[string webRelativeUrl]
	{
		get
		{
			CommonUtilities.ConfirmNotNullOrEmptyString(webRelativeUrl, "webRelativeUrl");
			SPFile file = ListItemCollection.List.Lists.Web.GetFile(webRelativeUrl);
			if (file.Exists)
			{
				return EnsureItemIsUnique(ListItemCollection[file.Item.UniqueId]);
			}
			return null;
		}
	}

	internal bool IsQueryInUtc => isQueryInUtc;

	internal QueryBasedCollection()
	{
	}

	internal QueryBasedCollection(SPList list, SPQuery query)
		: base((SPBaseCollection)(object)list.GetItems(query))
	{
		initialize(list, query);
	}

	public bool QueryNext()
	{
		bool flag = true;
		if (internalQuery != null)
		{
			_003F val = internalQuery;
			SPBaseCollection internalCollection = base.InternalCollection;
			((SPQuery)val).ListItemCollectionPosition = ((SPListItemCollection)((internalCollection is SPListItemCollection) ? internalCollection : null)).ListItemCollectionPosition;
			flag = null == internalQuery.ListItemCollectionPosition;
			if (!flag)
			{
				base.InternalCollection = (SPBaseCollection)(object)internalList.GetItems(internalQuery);
			}
		}
		return !flag;
	}

	protected T EnsureItemIsUnique(SPListItem item)
	{
		if (!returnedObjects.ContainsKey(((SPItem)item).ID))
		{
			T value = CreateItemInstance(item);
			returnedObjects[((SPItem)item).ID] = value;
		}
		return returnedObjects[((SPItem)item).ID];
	}

	internal override T GetItem(int index)
	{
		return EnsureItemIsUnique(ListItemCollection[index]);
	}

	private void initialize(SPList list, SPQuery query)
	{
		internalList = list;
		internalQuery = query;
		if (internalQuery != null)
		{
			isQueryInUtc = internalQuery.DatesInUtc;
		}
		else
		{
			isQueryInUtc = false;
		}
	}
}
