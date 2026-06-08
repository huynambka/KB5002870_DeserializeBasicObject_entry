using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class ColumnCollection : NamedMetadataObjectCollection<Column, Table>
{
	internal override void CompareWith(MetadataObjectCollection<Column, Table> other, CopyContext copyContext, Action<Column> invokeOnRemoved, Action<Column> invokeOnAdded, Action<Column, Column> invokeOnMatching)
	{
		ColumnCollection columnCollection = (ColumnCollection)other;
		bool flag = (copyContext.Flags & CopyFlags.IncludeObjectIds) == CopyFlags.IncludeObjectIds;
		bool flag2 = (copyContext.Flags & CopyFlags.Incremental) == CopyFlags.Incremental;
		invokeOnRemoved = invokeOnRemoved ?? ((Action<Column>)delegate
		{
		});
		invokeOnAdded = invokeOnAdded ?? ((Action<Column>)delegate
		{
		});
		invokeOnMatching = invokeOnMatching ?? ((Action<Column, Column>)delegate
		{
		});
		Dictionary<string, Column> dictionary = new Dictionary<string, Column>();
		Dictionary<string, Column> dictionary2 = new Dictionary<string, Column>();
		dictionary = this.Where((Column c) => c.Type == ColumnType.CalculatedTableColumn && !string.IsNullOrEmpty(c.SourceColumn)).ToDictionary((Column c) => c.SourceColumn);
		dictionary2 = columnCollection.Where((Column c) => c.Type == ColumnType.CalculatedTableColumn && !string.IsNullOrEmpty(c.SourceColumn)).ToDictionary((Column c) => c.SourceColumn);
		if (!flag2)
		{
			List<Column> list = new List<Column>();
			using (IEnumerator<Column> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Column current = enumerator.Current;
					if (flag && !current.Id.IsNull)
					{
						if (!columnCollection.Contains(current.Id))
						{
							list.Add(current);
						}
					}
					else if (current.Type == ColumnType.CalculatedTableColumn)
					{
						if (!dictionary2.ContainsKey(current.SourceColumn))
						{
							list.Add(current);
						}
					}
					else if (!columnCollection.ContainsName(current.Name))
					{
						list.Add(current);
					}
				}
			}
			foreach (Column item in list)
			{
				invokeOnRemoved(item);
			}
		}
		List<Column> list2 = new List<Column>();
		foreach (Column item2 in columnCollection)
		{
			Utils.Verify(!flag || !item2.Id.IsNull, "If we compare collections using Ids, then objects in 'other' collection must have Ids");
			if (flag && !item2.Id.IsNull && Contains(item2.Id))
			{
				invokeOnMatching(base[item2.Id], item2);
			}
			else if (item2.Type == ColumnType.CalculatedTableColumn && !string.IsNullOrEmpty(item2.SourceColumn) && dictionary.ContainsKey(item2.SourceColumn))
			{
				invokeOnMatching(dictionary[item2.SourceColumn], item2);
			}
			else if (item2.Type != ColumnType.CalculatedTableColumn && ContainsName(item2.Name))
			{
				invokeOnMatching(base[item2.Name], item2);
			}
			else
			{
				list2.Add(item2);
			}
		}
		if (flag2)
		{
			List<Column> list3 = new List<Column>();
			using (IEnumerator<Column> enumerator4 = GetEnumerator())
			{
				while (enumerator4.MoveNext())
				{
					Column current4 = enumerator4.Current;
					if (current4.Id.IsNull)
					{
						list3.Add(current4);
					}
				}
			}
			foreach (Column item3 in list3)
			{
				invokeOnRemoved(item3);
			}
		}
		foreach (Column item4 in list2)
		{
			invokeOnAdded(item4);
		}
	}

	internal ColumnCollection(Table parent)
		: base(ObjectType.Column, parent)
	{
	}

	internal ColumnCollection(Table parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Column, parent, comparerInfo)
	{
	}
}
