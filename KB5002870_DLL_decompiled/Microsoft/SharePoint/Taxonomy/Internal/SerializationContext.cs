using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class SerializationContext<T> where T : SharedItem
{
	private Dictionary<int, T> itemCollection;

	private Dictionary<int, int> itemIdToOrder;

	private Dictionary<int, int> orderToItemId;

	private List<T> itemList;

	internal int Count
	{
		get
		{
			int result = 0;
			if (itemList != null)
			{
				result = itemList.Count;
			}
			else if (itemCollection != null)
			{
				result = itemCollection.Count;
			}
			return result;
		}
	}

	internal T this[int index]
	{
		get
		{
			if (ItemCollection != null)
			{
				return ItemCollection[index];
			}
			return null;
		}
	}

	internal Dictionary<int, T> ItemCollection => itemCollection;

	internal bool IsForWholeTermSet => ItemIdToOrder != null;

	internal Dictionary<int, int> ItemIdToOrder => itemIdToOrder;

	internal Dictionary<int, int> OrderToItemId => orderToItemId;

	internal List<T> ItemList => itemList;

	internal SerializationContext(Dictionary<int, T> items, Dictionary<int, int> itemIdToOrder, Dictionary<int, int> orderToItemId)
	{
		itemCollection = items;
		this.itemIdToOrder = itemIdToOrder;
		this.orderToItemId = orderToItemId;
	}

	internal SerializationContext(List<T> itemList)
	{
		this.itemList = itemList;
	}

	internal void TrimTermSet(List<int> unavailableTermIds, Stack<SharedTerm> deprecatedTerms)
	{
		List<int> termIdsToTrim = GetTermIdsToTrim(unavailableTermIds, deprecatedTerms);
		foreach (int item in termIdsToTrim)
		{
			itemCollection.Remove(item);
			if (itemIdToOrder != null && orderToItemId != null && itemIdToOrder.ContainsKey(item))
			{
				orderToItemId.Remove(itemIdToOrder[item]);
				itemIdToOrder.Remove(item);
			}
		}
	}

	private List<int> GetTermIdsToTrim(List<int> unavailableTermIds, Stack<SharedTerm> stack)
	{
		List<int> list = new List<int>();
		T val = itemCollection[0];
		int id = val.Id;
		if (stack.Count > 0)
		{
			SharedTerm sharedTerm = stack.Pop();
			do
			{
				if (!list.Contains(sharedTerm.Id))
				{
					list.Add(sharedTerm.Id);
					SharedTermMembership sharedTermMembership = null;
					if (sharedTerm.Memberships.ContainsKey(id))
					{
						sharedTermMembership = sharedTerm.Memberships[id];
					}
					if (sharedTermMembership != null && sharedTermMembership.ChildTermIds.Count > 0)
					{
						foreach (int childTermId in sharedTermMembership.ChildTermIds)
						{
							SharedTerm sharedTerm2 = null;
							if (itemCollection.ContainsKey(childTermId))
							{
								sharedTerm2 = itemCollection[childTermId] as SharedTerm;
							}
							if (sharedTerm2 != null)
							{
								stack.Push(sharedTerm2);
								continue;
							}
							ULS.SendTraceTag(1731211385u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Term membership is missing for term {0} in term set {1}", childTermId, id);
						}
					}
				}
				sharedTerm = ((stack.Count <= 0) ? null : stack.Pop());
			}
			while (sharedTerm != null);
		}
		foreach (int unavailableTermId in unavailableTermIds)
		{
			if (!list.Contains(unavailableTermId))
			{
				list.Add(unavailableTermId);
			}
		}
		return list;
	}
}
