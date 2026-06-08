using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Server.Search.Administration.DataConsistency;

public static class DataConsistencyUtils
{
	public static readonly Guid MaintenanceTenantGuid = new Guid("56CE0193-EC85-4442-AE4C-C0CD4C348C78");

	public static List<long> Diff(List<long> sourceA, List<long> sourceB)
	{
		if (sourceA == null)
		{
			throw new ArgumentException("The source cannot be null.");
		}
		if (!sourceA.Any())
		{
			return new List<long>();
		}
		if (sourceB == null || !sourceB.Any())
		{
			return sourceA;
		}
		return sourceA.Except(sourceB).ToList();
	}

	public static IDictionary<Guid, long[]> Diff(IDictionary<Guid, long[]> sourceA, IDictionary<Guid, long[]> sourceB)
	{
		Dictionary<Guid, long[]> dictionary = new Dictionary<Guid, long[]>();
		if (sourceA == null)
		{
			throw new ArgumentException("The source cannot be null.");
		}
		if (sourceB == null || !sourceB.Any())
		{
			return sourceA;
		}
		foreach (KeyValuePair<Guid, long[]> item in sourceA)
		{
			if (sourceB.TryGetValue(item.Key, out var value))
			{
				List<long> sourceB2 = new List<long>(value);
				List<long> sourceA2 = new List<long>(item.Value);
				List<long> list = new List<long>();
				list.AddRange(Diff(sourceA2, sourceB2));
				if (list.Count > 0)
				{
					dictionary.Add(item.Key, list.ToArray());
				}
			}
			else
			{
				dictionary.Add(item.Key, item.Value);
			}
		}
		return dictionary;
	}

	public static void DictonaryAddRange(IDictionary<Guid, long[]> source, ref IDictionary<Guid, long[]> target)
	{
		if (source == null || target == null)
		{
			return;
		}
		foreach (KeyValuePair<Guid, long[]> item in source)
		{
			if (!target.TryGetValue(item.Key, out var value))
			{
				target.Add(item);
				continue;
			}
			List<long> list = new List<long>(value);
			list.AddRange(item.Value);
			target[item.Key] = list.ToArray();
		}
	}

	public static long TotalIdCount(IDictionary<Guid, long[]> dictionary)
	{
		if (dictionary == null)
		{
			return 0L;
		}
		return dictionary.Sum((KeyValuePair<Guid, long[]> d) => d.Value.Count());
	}
}
