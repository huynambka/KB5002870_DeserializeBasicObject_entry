using System;
using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export.Engine;

internal class SpreadsheetMLSharedResourceContainer<T> where T : SpreadsheetMLSharedResource
{
	public const int NotFound = -1;

	private object instanceLock = new object();

	private Dictionary<string, int> childOrdinals = new Dictionary<string, int>();

	private Dictionary<string, int> childRegistrationCount = new Dictionary<string, int>();

	private Dictionary<int, T> children = new Dictionary<int, T>();

	public T this[int ordinalIndex]
	{
		get
		{
			lock (instanceLock)
			{
				if (!children.ContainsKey(ordinalIndex))
				{
					return null;
				}
				return children[ordinalIndex];
			}
		}
	}

	public int Count => childOrdinals.Count;

	public int RegisterResource(T child)
	{
		lock (instanceLock)
		{
			if (child == null || child.Key == null)
			{
				throw new ArgumentException();
			}
			if (childOrdinals.ContainsKey(child.Key))
			{
				childRegistrationCount[child.Key]++;
				return childOrdinals[child.Key];
			}
			int count = childOrdinals.Count;
			childOrdinals.Add(child.Key, count);
			childRegistrationCount.Add(child.Key, 1);
			children.Add(count, child);
			return count;
		}
	}

	public int GetRegistrationCount(T child)
	{
		lock (instanceLock)
		{
			if (child == null || child.Key == null)
			{
				throw new ArgumentException();
			}
			if (!childRegistrationCount.ContainsKey(child.Key))
			{
				throw new ArgumentException();
			}
			return childRegistrationCount[child.Key];
		}
	}
}
