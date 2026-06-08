using System;
using System.Collections.Generic;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Calculation;

internal sealed class RecalcList
{
	private const int HashThreashold = 32;

	private readonly List<RecalcItem> list;

	private readonly Page page;

	private int unsolvedCount;

	private Dictionary<RecalcItem, int> recalcHashTable;

	private bool useHashTable;

	internal int UnsolvedCount => unsolvedCount;

	internal RecalcList(Page page)
	{
		list = new List<RecalcItem>();
		this.page = page;
		unsolvedCount = 0;
	}

	internal void Add(PropertyRef propertyRef)
	{
		if (propertyRef.TreeRef.IsEmpty)
		{
			throw new ArgumentException("recalc: propertyRef is not an absolute reference.");
		}
		RecalcItem recalcItem = new RecalcItem(propertyRef);
		checked
		{
			int value;
			if (useHashTable)
			{
				if (!recalcHashTable.TryGetValue(recalcItem, out value))
				{
					value = -1;
				}
			}
			else
			{
				value = list.Count - 1;
				while (value >= 0 && !list[value].Equals(recalcItem))
				{
					value--;
				}
			}
			if (value < 0)
			{
				list.Add(recalcItem);
				unsolvedCount++;
				if (useHashTable)
				{
					recalcHashTable.Add(recalcItem, list.Count - 1);
				}
			}
			else
			{
				RecalcItem recalcItem2 = list[value];
				if (recalcItem2.State == RecalcState.Solved)
				{
					recalcItem2.State = RecalcState.Unsolved;
					unsolvedCount++;
				}
			}
			if (list.Count > 32 && !useHashTable)
			{
				CreateRecalcHashTable();
			}
		}
	}

	internal void Clear()
	{
		list.Clear();
		unsolvedCount = 0;
		if (recalcHashTable != null)
		{
			recalcHashTable.Clear();
		}
	}

	internal bool Find(PropertyRef propertyRef)
	{
		RecalcItem recalcItem = new RecalcItem(propertyRef);
		checked
		{
			if (useHashTable)
			{
				if (recalcHashTable.TryGetValue(recalcItem, out var _))
				{
					return true;
				}
			}
			else
			{
				for (int value = list.Count - 1; value >= 0; value--)
				{
					if (list[value].Equals(recalcItem))
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	internal void Recalc()
	{
		checked
		{
			for (int i = 0; i < list.Count; i++)
			{
				RecalcItem recalcItem = list[i];
				if (recalcItem.State == RecalcState.Unsolved)
				{
					recalcItem.Recalculate(page);
					if (recalcItem.State != RecalcState.Unsolved)
					{
						unsolvedCount--;
					}
				}
			}
		}
	}

	public List<RecalcItem>.Enumerator GetEnumerator()
	{
		return list.GetEnumerator();
	}

	private void CreateRecalcHashTable()
	{
		recalcHashTable = new Dictionary<RecalcItem, int>(new RecalcItem.Comparer());
		for (int i = 0; i < list.Count; i = checked(i + 1))
		{
			recalcHashTable.Add(list[i], i);
		}
		useHashTable = true;
	}
}
