using System;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

[Serializable]
public class ItemStack
{
	private LinkedList<ItemStackEntryBase> m_list = new LinkedList<ItemStackEntryBase>();

	private bool m_inForEachRecord;

	internal bool InForEachRecord => m_inForEachRecord;

	internal void Push(ItemStackEntryBase item, bool isForEachRecord)
	{
		if (isForEachRecord && !m_inForEachRecord)
		{
			item.OutermostForEachRecordEntry = true;
			m_inForEachRecord = true;
		}
		m_list.AddFirst(item);
	}

	internal ItemStackEntryBase Pop()
	{
		ItemStackEntryBase itemStackEntryBase = null;
		if (m_list.First != null)
		{
			itemStackEntryBase = m_list.First.Value;
			m_list.RemoveFirst();
		}
		if (itemStackEntryBase.OutermostForEachRecordEntry)
		{
			m_inForEachRecord = false;
		}
		return itemStackEntryBase;
	}

	internal bool IsFirstItem(ItemStackEntryBase item)
	{
		return m_list.First.Value == item;
	}

	internal void RemoveItem(ItemStackEntryBase entry)
	{
		m_list.Remove(entry);
	}

	internal bool IsEditOk(ItemStackEntryBase item)
	{
		if (m_inForEachRecord)
		{
			return item.OutermostForEachRecordEntry;
		}
		return true;
	}

	internal bool IsEditOperation()
	{
		bool result = false;
		foreach (ItemStackEntryBase item in m_list)
		{
			if (item is DataItemStackEntry { UnlockedForEdit: not false })
			{
				result = true;
				break;
			}
		}
		return result;
	}

	internal DataItemStackEntry TryGetUnlockedItem()
	{
		DataItemStackEntry result = null;
		foreach (ItemStackEntryBase item in m_list)
		{
			if (item is DataItemStackEntry { UnlockedForEdit: not false } dataItemStackEntry)
			{
				result = dataItemStackEntry;
				break;
			}
		}
		return result;
	}

	internal ItemStackEntryBase FindItemWithAlias(string alias)
	{
		ItemStackEntryBase result = null;
		if (alias == null || string.IsNullOrEmpty(alias))
		{
			result = m_list.First.Value;
		}
		else
		{
			foreach (ItemStackEntryBase item in m_list)
			{
				if (item.Alias != null && item.Alias.Equals(alias, StringComparison.OrdinalIgnoreCase))
				{
					result = item;
					break;
				}
			}
		}
		return result;
	}
}
