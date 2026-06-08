using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;

namespace Cobalt.Base.Collections;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(CollectionDebugView<>))]
public class ArrayBuilder<TElement> : IListEx<TElement>, IList<TElement>, ICollection<TElement>, IEnumerable<TElement>, IEnumerable
{
	private struct ArrayElementInterval
	{
		public readonly int Index;

		public readonly int Count;

		public ArrayElementInterval(int index, int count)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			Index = index;
			Count = count;
		}

		public override string ToString()
		{
			return $"Array:i={Index},c={Count}";
		}
	}

	private struct SegmentElementInterval
	{
		public readonly int Index;

		public readonly int Count;

		public SegmentElementInterval(int index, int count)
		{
			Index = index;
			Count = count;
		}

		public override string ToString()
		{
			return $"Segment:i={Index},c={Count}";
		}
	}

	[DebuggerDisplay("Count = {CountOfElements}")]
	[DebuggerTypeProxy(typeof(CollectionDebugView<>))]
	public abstract class ArraySegment : IEnumerable<TElement>, IEnumerable
	{
		public abstract int CountOfElements { get; }

		public abstract ArrayBuilderSegmentType SegmentType { get; }

		public abstract IReadOnlyList<TElement> BackingList { get; }

		public abstract int BackingListOffset { get; }

		public abstract IEnumerator<TElement> GetEnumerator();

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public abstract int ArrayRelativeIndexToBackingListOffset(int index);
	}

	private abstract class InternalArraySegment : ArraySegment
	{
		private int _minIndex;

		private int _maxIndex;

		protected LinkedListNode<InternalArraySegment> LinkedListNode { get; private set; }

		private InternalArraySegment Previous
		{
			get
			{
				if (LinkedListNode.Previous == null)
				{
					return null;
				}
				return LinkedListNode.Previous.Value;
			}
		}

		public InternalArraySegment Next
		{
			get
			{
				if (LinkedListNode.Next == null)
				{
					return null;
				}
				return LinkedListNode.Next.Value;
			}
		}

		public int MinIndex => _minIndex;

		public int MaxIndex => _maxIndex;

		public void SetLinkedListNode(LinkedListNode<InternalArraySegment> linkedListNode)
		{
			if (LinkedListNode != null)
			{
				throw new InvalidOperationException();
			}
			LinkedListNode = linkedListNode;
			Recalc();
		}

		protected SegmentElementInterval ToSegmentElementInterval(ArrayElementInterval arrayInterval)
		{
			if (arrayInterval.Index < MinIndex || arrayInterval.Index > MaxIndex)
			{
				throw new IndexOutOfRangeException();
			}
			checked
			{
				int num = arrayInterval.Index - MinIndex;
				if (CountOfElements - num < arrayInterval.Count)
				{
					throw new ArgumentException();
				}
				return new SegmentElementInterval(num, arrayInterval.Count);
			}
		}

		private void SetIndexes(int previousMax)
		{
			_minIndex = previousMax;
			_maxIndex = checked(previousMax + CountOfElements);
		}

		public abstract TElement Get(int index);

		public abstract void Set(ArrayElementInterval interval, TElement value);

		public abstract void Insert(ArrayElementInterval interval, TElement value);

		public abstract void RemoveRange(ArrayElementInterval interval);

		public abstract InternalArraySegment Clone(ArrayBuilder<TElement> arrayBuilder);

		public override int ArrayRelativeIndexToBackingListOffset(int index)
		{
			if (index < MinIndex || index >= MaxIndex)
			{
				throw new IndexOutOfRangeException();
			}
			return checked(BackingListOffset + (index - MinIndex));
		}

		protected void Recalc()
		{
			if (LinkedListNode == null)
			{
				return;
			}
			int indexes = 0;
			foreach (InternalArraySegment item in LinkedListNode.List)
			{
				item.SetIndexes(indexes);
				indexes = item.MaxIndex;
			}
		}
	}

	private class WriteableArraySegment : InternalArraySegment
	{
		private readonly List<TElement> _list;

		public override int CountOfElements => _list.Count;

		public override ArrayBuilderSegmentType SegmentType => ArrayBuilderSegmentType.Writeable;

		public override IReadOnlyList<TElement> BackingList => _list;

		public override int BackingListOffset => 0;

		public WriteableArraySegment()
		{
			_list = new List<TElement>();
		}

		public WriteableArraySegment(IEnumerable<TElement> source)
		{
			_list = new List<TElement>(source);
			Recalc();
		}

		public override IEnumerator<TElement> GetEnumerator()
		{
			return _list.GetEnumerator();
		}

		public override TElement Get(int index)
		{
			if (index < base.MinIndex || index >= base.MaxIndex)
			{
				throw new IndexOutOfRangeException();
			}
			return _list[checked(index - base.MinIndex)];
		}

		public override void Set(ArrayElementInterval interval, TElement value)
		{
			if (interval.Count != 1)
			{
				throw new ArgumentException();
			}
			_list[ToSegmentElementInterval(interval).Index] = value;
		}

		public override void Insert(ArrayElementInterval interval, TElement value)
		{
			if (interval.Count != 0)
			{
				throw new ArgumentException();
			}
			_list.Insert(ToSegmentElementInterval(interval).Index, value);
			Recalc();
		}

		public override void RemoveRange(ArrayElementInterval interval)
		{
			SegmentElementInterval segmentElementInterval = ToSegmentElementInterval(interval);
			_list.RemoveRange(segmentElementInterval.Index, segmentElementInterval.Count);
			Recalc();
			if (_list.Count == 0)
			{
				base.LinkedListNode.List.Remove(base.LinkedListNode);
			}
		}

		public override InternalArraySegment Clone(ArrayBuilder<TElement> arrayBuilder)
		{
			return new WriteableArraySegment(this);
		}
	}

	private class ImmutableArraySegment : InternalArraySegment
	{
		private readonly IImmutableList<TElement> _array;

		private int _arrayOffset;

		private int _length;

		public override int CountOfElements => _length;

		public override ArrayBuilderSegmentType SegmentType => ArrayBuilderSegmentType.Immutable;

		public override IReadOnlyList<TElement> BackingList => (IReadOnlyList<TElement>)_array;

		public override int BackingListOffset => _arrayOffset;

		public ImmutableArraySegment(IImmutableList<TElement> array)
			: this(array, 0, ((IReadOnlyCollection<TElement>)array).Count)
		{
		}

		private ImmutableArraySegment(IImmutableList<TElement> array, int arrayOffset, int length)
		{
			_array = array;
			_arrayOffset = arrayOffset;
			_length = length;
			Recalc();
		}

		public override IEnumerator<TElement> GetEnumerator()
		{
			checked
			{
				for (int i = 0; i < _length; i++)
				{
					yield return ((IReadOnlyList<TElement>)_array)[_arrayOffset + i];
				}
			}
		}

		public override TElement Get(int index)
		{
			if (index < base.MinIndex || index >= base.MaxIndex)
			{
				throw new IndexOutOfRangeException();
			}
			return ((IReadOnlyList<TElement>)_array)[checked(_arrayOffset + (index - base.MinIndex))];
		}

		public override void Set(ArrayElementInterval interval, TElement value)
		{
			if (interval.Count != 1)
			{
				throw new ArgumentException();
			}
			ReplaceRange(ToSegmentElementInterval(interval), new WriteableArraySegment(value.AsEnumerable()));
		}

		public override void Insert(ArrayElementInterval interval, TElement value)
		{
			if (interval.Count != 0)
			{
				throw new ArgumentException();
			}
			SegmentElementInterval interval2 = ToSegmentElementInterval(interval);
			WriteableArraySegment writeableArraySegment = new WriteableArraySegment();
			Split(interval2, writeableArraySegment);
			writeableArraySegment.Insert(interval, value);
		}

		public override void RemoveRange(ArrayElementInterval interval)
		{
			ReplaceRange(ToSegmentElementInterval(interval), null);
		}

		public override InternalArraySegment Clone(ArrayBuilder<TElement> arrayBuilder)
		{
			return new ImmutableArraySegment(_array, _arrayOffset, _length);
		}

		private void ReplaceRange(SegmentElementInterval interval, InternalArraySegment replacement)
		{
			checked
			{
				if (interval.Index == 0)
				{
					_arrayOffset += interval.Count;
					_length -= interval.Count;
					Recalc();
					replacement?.SetLinkedListNode(base.LinkedListNode.List.AddBefore(base.LinkedListNode, replacement));
				}
				else if (interval.Index + interval.Count >= _length)
				{
					_length -= interval.Count;
					Recalc();
					replacement?.SetLinkedListNode(base.LinkedListNode.List.AddAfter(base.LinkedListNode, replacement));
				}
				else
				{
					Split(interval, replacement);
				}
				if (_length == 0)
				{
					base.LinkedListNode.List.Remove(base.LinkedListNode);
				}
			}
		}

		private void Split(SegmentElementInterval interval, InternalArraySegment segmentToInsert = null)
		{
			if (interval.Index == 0)
			{
				if (segmentToInsert == null || interval.Count > 0)
				{
					throw new InvalidOperationException();
				}
				segmentToInsert.SetLinkedListNode(base.LinkedListNode.List.AddBefore(base.LinkedListNode, segmentToInsert));
			}
			else if (interval.Index == _length)
			{
				if (segmentToInsert == null || interval.Count > 0)
				{
					throw new InvalidOperationException();
				}
				segmentToInsert.SetLinkedListNode(base.LinkedListNode.List.AddAfter(base.LinkedListNode, segmentToInsert));
			}
			else
			{
				ImmutableArraySegment immutableArraySegment = checked(new ImmutableArraySegment(_array, _arrayOffset + interval.Index + interval.Count, _length - interval.Index - interval.Count));
				immutableArraySegment.SetLinkedListNode(base.LinkedListNode.List.AddAfter(base.LinkedListNode, immutableArraySegment));
				_length = interval.Index;
				Recalc();
				segmentToInsert?.SetLinkedListNode(base.LinkedListNode.List.AddAfter(base.LinkedListNode, segmentToInsert));
			}
		}
	}

	private readonly LinkedList<InternalArraySegment> _segments;

	public int Count => (_segments.Last != null) ? _segments.Last.Value.MaxIndex : 0;

	public bool IsReadOnly => false;

	public virtual TElement this[int index]
	{
		get
		{
			return GetSegment(index).Get(index);
		}
		set
		{
			GetSegment(index).Set(GetInterval(index, 1), value);
			RaiseUpdateEvent();
		}
	}

	public IEnumerable<ArraySegment> Segments => _segments;

	public event EventHandler<EventArgs> UpdateEvent;

	public ArrayBuilder()
	{
		_segments = new LinkedList<InternalArraySegment>();
	}

	public ArrayBuilder(IImmutableList<TElement> source)
	{
		_segments = new LinkedList<InternalArraySegment>();
		Replace(source);
	}

	public ArrayBuilder(IEnumerable<TElement> source)
	{
		_segments = new LinkedList<InternalArraySegment>();
		Replace(source);
	}

	public ArrayBuilder(ArrayBuilder<TElement> source)
	{
		_segments = new LinkedList<InternalArraySegment>();
		foreach (InternalArraySegment segment in source._segments)
		{
			InternalArraySegment internalArraySegment = segment.Clone(this);
			internalArraySegment.SetLinkedListNode(_segments.AddLast(internalArraySegment));
		}
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(this.Select((TElement x) => x.GetHashCode()));
	}

	public IEnumerator<TElement> GetEnumerator()
	{
		return _segments.SelectMany((InternalArraySegment x) => x).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(TElement item)
	{
		Insert(Count, item);
	}

	public void Clear()
	{
		_segments.Clear();
		RaiseUpdateEvent();
	}

	public bool Contains(TElement item)
	{
		using (IEnumerator<TElement> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				TElement current = enumerator.Current;
				if (EqualityComparer<TElement>.Default.Equals(current, item))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void CopyTo(TElement[] array, int arrayIndex)
	{
		using IEnumerator<TElement> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			TElement current = enumerator.Current;
			array[checked(arrayIndex++)] = current;
		}
	}

	public bool Remove(TElement item)
	{
		int num = IndexOf(item);
		if (num < 0)
		{
			return false;
		}
		RemoveAt(num);
		return true;
	}

	public int IndexOf(TElement item)
	{
		int num = 0;
		using (IEnumerator<TElement> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				TElement current = enumerator.Current;
				if (EqualityComparer<TElement>.Default.Equals(item, current))
				{
					return num;
				}
				num = checked(num + 1);
			}
		}
		return -1;
	}

	public virtual void Insert(int index, TElement item)
	{
		InternalInsert(index, item);
	}

	public void RemoveAt(int index)
	{
		GetSegment(index).RemoveRange(GetInterval(index, 1));
		RaiseUpdateEvent();
	}

	public void RemoveRange(int index, int count)
	{
		ArrayElementInterval arrayElementInterval = GetInterval(index, count);
		checked
		{
			while (arrayElementInterval.Count > 0)
			{
				InternalArraySegment segment = GetSegment(arrayElementInterval.Index);
				ArrayElementInterval interval = new ArrayElementInterval(arrayElementInterval.Index, Math.Min(arrayElementInterval.Count, segment.MaxIndex - arrayElementInterval.Index));
				segment.RemoveRange(interval);
				arrayElementInterval = new ArrayElementInterval(arrayElementInterval.Index, arrayElementInterval.Count - interval.Count);
			}
			RaiseUpdateEvent();
		}
	}

	public void InsertRange(int index, IEnumerable<TElement> items)
	{
		foreach (TElement item in items)
		{
			InternalInsert(checked(index++), item, fireUpdateEvent: false);
		}
		RaiseUpdateEvent();
	}

	public void Replace(IImmutableList<TElement> source)
	{
		ReplaceInternal(source, fireUpdateEvent: true);
	}

	protected void ReplaceInternal(IImmutableList<TElement> source, bool fireUpdateEvent)
	{
		_segments.Clear();
		ImmutableArraySegment immutableArraySegment = new ImmutableArraySegment(source);
		immutableArraySegment.SetLinkedListNode(_segments.AddFirst(immutableArraySegment));
		if (fireUpdateEvent)
		{
			RaiseUpdateEvent();
		}
	}

	public void Replace(IEnumerable<TElement> source)
	{
		_segments.Clear();
		WriteableArraySegment writeableArraySegment = new WriteableArraySegment(source);
		writeableArraySegment.SetLinkedListNode(_segments.AddFirst(writeableArraySegment));
		RaiseUpdateEvent();
	}

	protected void RaiseUpdateEvent()
	{
		if (this.UpdateEvent != null)
		{
			this.UpdateEvent(this, EventArgs.Empty);
		}
	}

	public int BinarySearch(TElement element, Comparer<TElement> comparer)
	{
		int compares;
		return BinarySearch(element, comparer, out compares);
	}

	public int BinarySearch(TElement element, Comparer<TElement> comparer, out int compares)
	{
		comparer = comparer ?? Comparer<TElement>.Default;
		compares = 0;
		int num = 0;
		checked
		{
			int num2 = Count - 1;
			while (num <= num2)
			{
				int num3 = num + (num2 - num >> 1);
				int num4 = comparer.Compare(this[num3], element);
				compares++;
				if (num4 == 0)
				{
					return num3;
				}
				if (num4 < 0)
				{
					num = num3 + 1;
				}
				else
				{
					num2 = num3 - 1;
				}
			}
			return ~num;
		}
	}

	protected void GetElementBackingList(int index, out IReadOnlyList<TElement> backingList, out int backingListOffset)
	{
		InternalArraySegment segment = GetSegment(index);
		backingList = segment.BackingList;
		backingListOffset = segment.BackingListOffset;
	}

	private ArrayElementInterval GetInterval(int index, int count)
	{
		if (index < 0)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		if (checked(Count - index) < count)
		{
			throw new ArgumentException();
		}
		return new ArrayElementInterval(index, count);
	}

	private InternalArraySegment GetSegment(int index, bool lastSegmentIfMaxIndex = false)
	{
		foreach (InternalArraySegment segment in _segments)
		{
			if (index >= segment.MinIndex && (index < segment.MaxIndex || (lastSegmentIfMaxIndex && segment.Next == null && index == segment.MaxIndex)))
			{
				return segment;
			}
		}
		throw new IndexOutOfRangeException();
	}

	protected void InternalInsert(int index, TElement item, bool fireUpdateEvent = true)
	{
		if (_segments.Count == 0)
		{
			WriteableArraySegment writeableArraySegment = new WriteableArraySegment();
			writeableArraySegment.SetLinkedListNode(_segments.AddFirst(writeableArraySegment));
		}
		GetSegment(index, lastSegmentIfMaxIndex: true).Insert(new ArrayElementInterval(index, 0), item);
		if (fireUpdateEvent)
		{
			RaiseUpdateEvent();
		}
	}
}
