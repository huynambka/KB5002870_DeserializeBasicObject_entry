using System;
using System.Collections;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal sealed class EntryPointsCollection : CollectionBase
{
	public EntryPoints this[int index] => (EntryPoints)base.List[index];

	public EntryPoints this[string customizationId]
	{
		get
		{
			if (customizationId == null || customizationId.Length == 0)
			{
				if (base.Count > 0)
				{
					return this[0];
				}
				return null;
			}
			EntryPointsEnumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				EntryPoints current = enumerator.Current;
				if (string.Compare(current.Id, customizationId, StringComparison.Ordinal) == 0)
				{
					return current;
				}
			}
			return null;
		}
	}

	public int Add(EntryPoints entryPoints)
	{
		return base.List.Add(entryPoints);
	}

	public int IndexOf(EntryPoints entryPoints)
	{
		return base.List.IndexOf(entryPoints);
	}

	public void Remove(EntryPoints entryPoints)
	{
		base.List.Remove(entryPoints);
	}

	public void CopyTo(EntryPoints[] entryPoints, int index)
	{
		base.List.CopyTo(entryPoints, index);
	}

	public void Insert(int index, EntryPoints value)
	{
		base.List.Insert(index, value);
	}

	public bool Contains(EntryPoints value)
	{
		return base.List.Contains(value);
	}

	public new EntryPointsEnumerator GetEnumerator()
	{
		return new EntryPointsEnumerator(this);
	}
}
