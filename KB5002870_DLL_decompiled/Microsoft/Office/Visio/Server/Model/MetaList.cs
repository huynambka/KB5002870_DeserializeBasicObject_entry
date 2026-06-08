using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal abstract class MetaList<T> : MetaObject, IEnumerable<T>, IEnumerable where T : MetaObject
{
	public int Count => base.ValueEntry.CountEntries(GetIndexer().Position.Group);

	public T this[int index] => (T)GetValue(index);

	internal MetaList(Entry entry)
		: base(entry)
	{
	}

	public IEnumerator<T> GetEnumerator()
	{
		int count = Count;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			object value = GetValue(i);
			if (value != null)
			{
				yield return (T)value;
			}
		}
	}

	public object GetValue(int index)
	{
		MetaProperty indexer = GetIndexer();
		Position entryPosition = new Position(indexer.Position.Group, index);
		Entry entryAtPosition = base.ValueEntry.GetEntryAtPosition(entryPosition);
		if (entryAtPosition == null)
		{
			throw new ArgumentException(null, "index");
		}
		if (indexer.IsComposite)
		{
			if (entryAtPosition.Value is ValueNode valueNode)
			{
				return MetaType.FromTypeId(valueNode.GetMetaType().TypeId).CreateObject(entryAtPosition);
			}
			return null;
		}
		return entryAtPosition.Value;
	}

	public void Add(T item)
	{
		MetaProperty indexer = GetIndexer();
		Position position = new Position(indexer.Position.Group, Count);
		base.ValueEntry.SetValueAtPosition(position, item.ValueEntry.Value);
	}

	public abstract MetaProperty GetIndexer();

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
