using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal class AncestorDescendentMap<T>
{
	private Dictionary<T, HashSet<T>> _ancestorsLookup;

	private Dictionary<T, HashSet<T>> _descendentsLookup;

	internal AncestorDescendentMap()
	{
		_ancestorsLookup = new Dictionary<T, HashSet<T>>();
		_descendentsLookup = new Dictionary<T, HashSet<T>>();
	}

	internal void AddParentChild(T parent, T child)
	{
		if (IsAncestorDescendent(parent, child))
		{
			return;
		}
		if (!_descendentsLookup.TryGetValue(parent, out var value))
		{
			value = new HashSet<T>();
			_descendentsLookup.Add(parent, value);
		}
		value.Add(child);
		if (!_ancestorsLookup.TryGetValue(child, out var value2))
		{
			value2 = new HashSet<T>();
			_ancestorsLookup.Add(child, value2);
		}
		value2.Add(parent);
		HashSet<T> value3 = null;
		HashSet<T> value4 = null;
		bool flag = _ancestorsLookup.TryGetValue(parent, out value3);
		bool flag2 = _descendentsLookup.TryGetValue(child, out value4);
		if (flag)
		{
			value2.UnionWith(value3);
			foreach (T item in value3)
			{
				HashSet<T> hashSet = _descendentsLookup[item];
				if (!hashSet.Contains(child))
				{
					if (flag2)
					{
						hashSet.UnionWith(value4);
					}
					hashSet.Add(child);
				}
			}
		}
		if (!flag2)
		{
			return;
		}
		value.UnionWith(value4);
		foreach (T item2 in value4)
		{
			HashSet<T> hashSet2 = _ancestorsLookup[item2];
			if (flag)
			{
				hashSet2.UnionWith(value3);
			}
			hashSet2.Add(parent);
		}
	}

	internal HashSet<T> AncestorsOf(T item)
	{
		if (_ancestorsLookup.TryGetValue(item, out var value))
		{
			return value;
		}
		return null;
	}

	internal HashSet<T> DescendentsOf(T item)
	{
		if (_descendentsLookup.TryGetValue(item, out var value))
		{
			return value;
		}
		return null;
	}

	internal bool IsAncestorDescendent(T ancestor, T descendent)
	{
		return DescendentsOf(ancestor)?.Contains(descendent) ?? false;
	}

	internal bool FindCommonAncestorDescendent(T x, T y, out T commonAncestor, out T commonDescendent)
	{
		commonAncestor = default(T);
		commonDescendent = default(T);
		HashSet<T> hashSet = DescendentsOf(x);
		HashSet<T> hashSet2 = DescendentsOf(y);
		if (hashSet != null)
		{
			if (hashSet.Contains(y))
			{
				commonAncestor = x;
				commonDescendent = y;
				return true;
			}
			if (hashSet2 != null)
			{
				foreach (T item in hashSet2)
				{
					if (hashSet.Contains(item))
					{
						commonAncestor = x;
						commonDescendent = item;
						return true;
					}
				}
			}
		}
		HashSet<T> hashSet3 = AncestorsOf(y);
		HashSet<T> hashSet4 = AncestorsOf(x);
		if (hashSet3 != null && hashSet4 != null)
		{
			foreach (T item2 in hashSet4)
			{
				if (hashSet3.Contains(item2))
				{
					commonAncestor = item2;
					commonDescendent = y;
					return true;
				}
			}
		}
		if (hashSet4 != null && hashSet2 != null)
		{
			foreach (T item3 in hashSet4)
			{
				HashSet<T> hashSet5 = DescendentsOf(item3);
				foreach (T item4 in hashSet2)
				{
					if (hashSet5.Contains(item4))
					{
						commonAncestor = item3;
						commonDescendent = item4;
						return true;
					}
				}
			}
		}
		return false;
	}
}
