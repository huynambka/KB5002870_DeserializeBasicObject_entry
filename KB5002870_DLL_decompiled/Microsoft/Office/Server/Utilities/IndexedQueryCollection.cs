using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Office.Server.Utilities;

internal sealed class IndexedQueryCollection : KeyedCollection<string, IndexedQuery>
{
	public FieldIndexDictionary ApplicableIndices
	{
		get
		{
			FieldIndexDictionary fieldIndexDictionary = new FieldIndexDictionary();
			using IEnumerator<IndexedQuery> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				IndexedQuery current = enumerator.Current;
				if (current != null && current.IndexToUse != null && !current.IndexToUse.IsNoIndex && !fieldIndexDictionary.Contains(current.IndexToUse.FieldIndexKey))
				{
					fieldIndexDictionary.AddIfKeyNotContained(current.IndexToUse);
				}
			}
			return fieldIndexDictionary;
		}
	}

	protected override string GetKeyForItem(IndexedQuery item)
	{
		if (item == null)
		{
			return string.Empty;
		}
		return item.IndexKey;
	}

	public void AddIfKeyNotContained(IndexedQuery item)
	{
		KeyedCollectionHelper.AddIfKeyNotContained(GetKeyForItem(item), item, this);
	}

	public override string ToString()
	{
		return base.Count + ": " + ApplicableIndices.ToString();
	}
}
