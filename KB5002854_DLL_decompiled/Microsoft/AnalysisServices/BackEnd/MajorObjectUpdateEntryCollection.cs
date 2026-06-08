using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class MajorObjectUpdateEntryCollection : ICollection<MajorObjectUpdateEntry>, IEnumerable<MajorObjectUpdateEntry>, IEnumerable
{
	private class ObjectEnumerator : IEnumerator, IDisposable
	{
		private UpdateEntryEnumerator updateEntryEnumerator;

		public object Current => updateEntryEnumerator.Current;

		public ObjectEnumerator(MajorObjectUpdateEntryCollection collection)
		{
			updateEntryEnumerator = new UpdateEntryEnumerator(collection);
		}

		public bool MoveNext()
		{
			return updateEntryEnumerator.MoveNext();
		}

		public void Reset()
		{
			updateEntryEnumerator.Reset();
		}

		public void Dispose()
		{
			if (updateEntryEnumerator != null)
			{
				updateEntryEnumerator.Dispose();
			}
		}
	}

	private class UpdateEntryEnumerator : IEnumerator<MajorObjectUpdateEntry>, IDisposable, IEnumerator
	{
		private int position;

		private MajorObjectUpdateEntryCollection collection;

		public MajorObjectUpdateEntry Current
		{
			get
			{
				if (position < 0 || position >= collection.Count)
				{
					throw new InvalidOperationException();
				}
				if (position < collection.tier1UpdateList.Count)
				{
					return collection.tier1UpdateList[position];
				}
				if (position < collection.tier1UpdateList.Count + collection.tier2UpdateList.Count)
				{
					return collection.tier2UpdateList[position - collection.tier1UpdateList.Count];
				}
				return collection.tier3UpdateList[position - collection.tier1UpdateList.Count - collection.tier2UpdateList.Count];
			}
		}

		object IEnumerator.Current => Current;

		public UpdateEntryEnumerator(MajorObjectUpdateEntryCollection collection)
		{
			position = -1;
			this.collection = collection;
		}

		public void Dispose()
		{
		}

		public bool MoveNext()
		{
			position++;
			return position < collection.Count;
		}

		public void Reset()
		{
			position = -1;
		}
	}

	private List<MajorObjectUpdateEntry> tier1UpdateList;

	private List<MajorObjectUpdateEntry> tier2UpdateList;

	private List<MajorObjectUpdateEntry> tier3UpdateList;

	public int Count => tier1UpdateList.Count + tier2UpdateList.Count + tier3UpdateList.Count;

	public bool IsReadOnly => false;

	public MajorObjectUpdateEntryCollection()
	{
		tier1UpdateList = new List<MajorObjectUpdateEntry>();
		tier2UpdateList = new List<MajorObjectUpdateEntry>();
		tier3UpdateList = new List<MajorObjectUpdateEntry>();
	}

	public void Add(MajorObjectUpdateEntry item)
	{
		if (item == null)
		{
			return;
		}
		List<MajorObjectUpdateEntry> list = new List<MajorObjectUpdateEntry>();
		using (IEnumerator<MajorObjectUpdateEntry> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				MajorObjectUpdateEntry current = enumerator.Current;
				if (item.Contains(current))
				{
					list.Add(current);
				}
			}
		}
		if (list.Count > 0)
		{
			foreach (MajorObjectUpdateEntry item2 in list)
			{
				Remove(item2);
			}
			AddUpdateEntry(item);
			return;
		}
		using (IEnumerator<MajorObjectUpdateEntry> enumerator3 = GetEnumerator())
		{
			while (enumerator3.MoveNext())
			{
				MajorObjectUpdateEntry current3 = enumerator3.Current;
				if (current3.Contains(item))
				{
					return;
				}
			}
		}
		AddUpdateEntry(item);
	}

	public void Clear()
	{
		tier1UpdateList.Clear();
		tier2UpdateList.Clear();
		tier3UpdateList.Clear();
	}

	public bool Contains(MajorObjectUpdateEntry item)
	{
		if (!tier1UpdateList.Contains(item) && !tier2UpdateList.Contains(item))
		{
			return tier3UpdateList.Contains(item);
		}
		return true;
	}

	public void CopyTo(MajorObjectUpdateEntry[] array, int arrayIndex)
	{
		throw new NotImplementedException();
	}

	public bool Remove(MajorObjectUpdateEntry item)
	{
		if (tier1UpdateList.Contains(item))
		{
			return tier1UpdateList.Remove(item);
		}
		if (tier2UpdateList.Contains(item))
		{
			return tier2UpdateList.Remove(item);
		}
		if (tier3UpdateList.Contains(item))
		{
			return tier3UpdateList.Remove(item);
		}
		return false;
	}

	public IEnumerator<MajorObjectUpdateEntry> GetEnumerator()
	{
		return new UpdateEntryEnumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new ObjectEnumerator(this);
	}

	internal void DoUpdate()
	{
		foreach (MajorObjectUpdateEntry tier1Update in tier1UpdateList)
		{
			tier1Update.DoUpdate();
		}
		foreach (MajorObjectUpdateEntry tier2Update in tier2UpdateList)
		{
			tier2Update.DoUpdate();
		}
		foreach (MajorObjectUpdateEntry tier3Update in tier3UpdateList)
		{
			tier3Update.DoUpdate();
		}
	}

	private void AddUpdateEntry(MajorObjectUpdateEntry updateEntry)
	{
		if (updateEntry != null)
		{
			Type majorObjectType = updateEntry.GetMajorObjectType();
			if (majorObjectType == typeof(DataSource) || majorObjectType == typeof(DataSourceView))
			{
				tier1UpdateList.Add(updateEntry);
			}
			else if (majorObjectType == typeof(Dimension))
			{
				tier2UpdateList.Add(updateEntry);
			}
			else
			{
				tier3UpdateList.Add(updateEntry);
			}
		}
	}
}
