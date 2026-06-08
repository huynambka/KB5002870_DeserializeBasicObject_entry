using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.Tabular;

[Guid("83BC7AED-4D6F-4e61-B396-565A491185FB")]
public sealed class TraceColumnCollection : ICollection, IEnumerable
{
	private class TraceColumnEnumerator : IEnumerator
	{
		private IEnumerator enumerator;

		private int count;

		private int currentPosition;

		public object Current
		{
			get
			{
				if (currentPosition >= count)
				{
					throw new InvalidOperationException();
				}
				return enumerator.Current;
			}
		}

		internal TraceColumnEnumerator(IEnumerator e, int count)
		{
			enumerator = e;
			this.count = count;
			currentPosition = -1;
		}

		public bool MoveNext()
		{
			if (currentPosition >= count)
			{
				return false;
			}
			currentPosition++;
			if (currentPosition >= count)
			{
				return false;
			}
			return enumerator.MoveNext();
		}

		public void Reset()
		{
			enumerator.Reset();
			count = -1;
		}
	}

	private TraceColumn[] items = (TraceColumn[])(object)new TraceColumn[Trace.TraceColumnCount];

	private int count;

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => this;

	public int Count => count;

	public TraceColumn this[int index]
	{
		get
		{
			if (index < 0 || index >= count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return items[index];
		}
	}

	void ICollection.CopyTo(Array array, int index)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (index < 0)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		if (index + count > array.Length)
		{
			throw new ArgumentException(SR.Collections_InvalidIndex);
		}
		int num = 0;
		while (num < count)
		{
			array.SetValue(items[num], index);
			num++;
			index++;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new TraceColumnEnumerator(items.GetEnumerator(), count);
	}

	internal TraceColumnCollection()
	{
	}

	public int Add(TraceColumn item)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected I4, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (Contains(item))
		{
			throw new InvalidOperationException(SR.Collections_ItemIsAlreadyInCollectionException(((object)item).ToString(), typeof(TraceColumn).Name, typeof(TraceColumnCollection).Name));
		}
		items[count] = (TraceColumn)(int)item;
		return count++;
	}

	public bool Contains(TraceColumn item)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between I4 and Unknown
		for (int i = 0; i < count; i++)
		{
			if ((int)items[i] == (int)item)
			{
				return true;
			}
		}
		return false;
	}

	public void Remove(TraceColumn item)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between I4 and Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		int i = -1;
		for (int j = 0; j < count; j++)
		{
			if ((int)items[j] == (int)item)
			{
				i = j;
				break;
			}
		}
		if (i == -1)
		{
			throw new InvalidOperationException(SR.Collections_ItemNotInCollectionException(((object)item).ToString()));
		}
		int num = i++;
		for (; i < count; i++)
		{
			items[num] = items[i];
			num++;
		}
		count--;
	}

	public void Clear()
	{
		count = 0;
	}

	internal void CopyTo(TraceColumnCollection col)
	{
		if (col == null)
		{
			throw new ArgumentNullException("col");
		}
		col.Clear();
		for (int i = 0; i < count; i++)
		{
			col.items[i] = items[i];
		}
		col.count = count;
	}
}
