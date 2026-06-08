using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class ListItemBasedCollection<T> : ListItemBasedReadOnlyCollection<T> where T : ListItemWrapper
{
	internal const uint MaxNumberItems = 2000u;

	public T this[string name] => GetItem(name);

	protected internal virtual string MaxNumberItemsExceededErrorMsg => Resources.GetFormattedString("CDErrorMaxItemsExceededError", 2000u);

	internal ListItemBasedCollection(SPListItemCollection listItemCollection)
		: base(listItemCollection)
	{
	}

	internal T GetItem(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		CamlQueryHelper camlQueryHelper = new CamlQueryHelper(base.ListItemCollection.SourceQuery);
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.Eq, "Name", (SPFieldType)2, name);
		SPQuery query = camlQueryHelper.Query;
		query.RowLimit = 2u;
		SPListItemCollection items = base.ListItemCollection.List.GetItems(query);
		if (((SPBaseCollection)items).Count != 1)
		{
			throw new ArgumentOutOfRangeException("name", Resources.GetString("ErrorInvalidCollectionIndexer"));
		}
		return CreateItemInstance(items[0]);
	}

	public T GetItemById(Guid id)
	{
		if (id.Equals(Guid.Empty))
		{
			throw new ArgumentNullException("id");
		}
		CamlQueryHelper camlQueryHelper = new CamlQueryHelper(base.ListItemCollection.SourceQuery);
		camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.Eq, "ItemId", (SPFieldType)2, id.ToString());
		SPQuery query = camlQueryHelper.Query;
		query.RowLimit = 1u;
		SPListItemCollection items = base.ListItemCollection.List.GetItems(query);
		if (((SPBaseCollection)items).Count != 1)
		{
			throw new ArgumentOutOfRangeException("id", Resources.GetString("ErrorInvalidCollectionIndexer"));
		}
		return CreateItemInstance(items[0]);
	}

	internal abstract T CreateItemInstance();

	public T Add()
	{
		EnsureItemsLimit();
		T result = CreateItemInstance();
		result.Initialize(base.ListItemCollection.Add(), isNew: true);
		MarkAsModified();
		return result;
	}

	protected internal void EnsureItemsLimit()
	{
		if ((base.ListItemCollection != null && base.ListItemCollection.List != null && (long)base.ListItemCollection.List.ItemCount >= 2000L) || (base.ListItemCollection != null && (long)((SPBaseCollection)base.ListItemCollection).Count >= 2000L))
		{
			throw new InvalidOperationException(MaxNumberItemsExceededErrorMsg);
		}
	}

	public void Delete(int index)
	{
		InternalDelete(index);
	}

	public void DeleteById(int id)
	{
		InternalDeleteById(id);
	}
}
