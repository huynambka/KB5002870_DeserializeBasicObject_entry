using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

internal sealed class IndexedQueue
{
	private readonly Dictionary<Guid, DateTime> index = new Dictionary<Guid, DateTime>();

	private readonly SortedList<DateTime, WorkItemBase> sortedList = new SortedList<DateTime, WorkItemBase>();

	public bool TryGetValue(Guid key, out WorkItemBase value)
	{
		value = null;
		if (index.TryGetValue(key, out var value2))
		{
			return sortedList.TryGetValue(value2, out value);
		}
		return false;
	}

	public void Enqueue(WorkItemBase item)
	{
		ArgumentValidator.ThrowIfNull("item", item);
		Guid primaryKey = item.GetPrimaryKey();
		DateTime dateTime = (item.ExecuteTimeUTC = AdjustExecuteTimeIfNecessary(item.ExecuteTimeUTC, item.ProcessNow));
		if (index.ContainsKey(primaryKey))
		{
			if (index[primaryKey] != dateTime)
			{
				sortedList.Remove(index[primaryKey]);
				sortedList.Add(dateTime, item);
				index[primaryKey] = dateTime;
			}
			else
			{
				sortedList[dateTime] = item;
			}
		}
		else
		{
			sortedList.Add(dateTime, item);
			index.Add(primaryKey, dateTime);
		}
	}

	public IList<WorkItemBase> Dequeue(int maxCount)
	{
		ArgumentValidator.ThrowIfZeroOrNegative("maxCount", maxCount);
		List<WorkItemBase> list = new List<WorkItemBase>(Math.Max(4, Math.Min(maxCount, Count() / 2)));
		DateTime utcNow = DateTime.UtcNow;
		while (list.Count < maxCount && !IsEmpty() && sortedList.Keys[0] <= utcNow)
		{
			WorkItemBase workItemBase = sortedList.Values[0];
			index.Remove(workItemBase.GetPrimaryKey());
			sortedList.RemoveAt(0);
			list.Add(workItemBase);
		}
		if (!list.Any())
		{
			return null;
		}
		return list;
	}

	public bool IsEmpty()
	{
		return !index.Any();
	}

	public int Count()
	{
		return index.Count;
	}

	private DateTime AdjustExecuteTimeIfNecessary(DateTime originalTime, bool insertToHead)
	{
		DateTime dateTime = originalTime;
		if (sortedList.Any())
		{
			if (insertToHead)
			{
				if (dateTime >= sortedList.Keys[0])
				{
					dateTime = sortedList.Keys[0] - new TimeSpan(0, 0, 1);
				}
			}
			else
			{
				for (; sortedList.ContainsKey(dateTime); dateTime += new TimeSpan(1L))
				{
				}
			}
		}
		return dateTime;
	}
}
