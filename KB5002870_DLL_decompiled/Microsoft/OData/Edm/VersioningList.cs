using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.OData.Edm;

internal abstract class VersioningList<TElement> : IEnumerable<TElement>, IEnumerable
{
	internal sealed class EmptyVersioningList : VersioningList<TElement>
	{
		public override int Count => 0;

		public override VersioningList<TElement> Add(TElement value)
		{
			return new LinkedVersioningList(this, value);
		}

		public override IEnumerator<TElement> GetEnumerator()
		{
			return new EmptyListEnumerator();
		}

		protected override TElement IndexedElement(int index)
		{
			throw new IndexOutOfRangeException();
		}

		protected override VersioningList<TElement> RemoveIndexedElement(int index)
		{
			throw new IndexOutOfRangeException();
		}
	}

	internal sealed class EmptyListEnumerator : IEnumerator<TElement>, IEnumerator, IDisposable
	{
		public TElement Current => default(TElement);

		object IEnumerator.Current => Current;

		public void Dispose()
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}

	internal sealed class LinkedVersioningList : VersioningList<TElement>
	{
		private readonly VersioningList<TElement> preceding;

		private readonly TElement last;

		public override int Count => preceding.Count + 1;

		public VersioningList<TElement> Preceding => preceding;

		public TElement Last => last;

		private int Depth
		{
			get
			{
				int num = 0;
				for (LinkedVersioningList linkedVersioningList = this; linkedVersioningList != null; linkedVersioningList = linkedVersioningList.Preceding as LinkedVersioningList)
				{
					num++;
				}
				return num;
			}
		}

		public LinkedVersioningList(VersioningList<TElement> preceding, TElement last)
		{
			this.preceding = preceding;
			this.last = last;
		}

		public override VersioningList<TElement> Add(TElement value)
		{
			if (Depth < 5)
			{
				return new LinkedVersioningList(this, value);
			}
			return new ArrayVersioningList(this, value);
		}

		public override IEnumerator<TElement> GetEnumerator()
		{
			return new LinkedListEnumerator(this);
		}

		protected override TElement IndexedElement(int index)
		{
			if (index == Count - 1)
			{
				return last;
			}
			return preceding.IndexedElement(index);
		}

		protected override VersioningList<TElement> RemoveIndexedElement(int index)
		{
			if (index == Count - 1)
			{
				return preceding;
			}
			return new LinkedVersioningList(preceding.RemoveIndexedElement(index), last);
		}
	}

	internal sealed class LinkedListEnumerator : IEnumerator<TElement>, IEnumerator, IDisposable
	{
		private readonly LinkedVersioningList list;

		private IEnumerator<TElement> preceding;

		private bool complete;

		public TElement Current
		{
			get
			{
				if (complete)
				{
					return list.Last;
				}
				return preceding.Current;
			}
		}

		object IEnumerator.Current => Current;

		public LinkedListEnumerator(LinkedVersioningList list)
		{
			this.list = list;
			preceding = list.Preceding.GetEnumerator();
		}

		public void Dispose()
		{
		}

		public bool MoveNext()
		{
			if (complete)
			{
				return false;
			}
			if (!preceding.MoveNext())
			{
				complete = true;
			}
			return true;
		}

		public void Reset()
		{
			preceding.Reset();
			complete = false;
		}
	}

	internal sealed class ArrayVersioningList : VersioningList<TElement>
	{
		private readonly TElement[] elements;

		public override int Count => elements.Length;

		public ArrayVersioningList(VersioningList<TElement> preceding, TElement last)
		{
			elements = new TElement[preceding.Count + 1];
			int num = 0;
			foreach (TElement item in preceding)
			{
				elements[num++] = item;
			}
			elements[num] = last;
		}

		private ArrayVersioningList(TElement[] elements)
		{
			this.elements = elements;
		}

		public TElement ElementAt(int index)
		{
			return elements[index];
		}

		public override VersioningList<TElement> Add(TElement value)
		{
			return new LinkedVersioningList(this, value);
		}

		public override IEnumerator<TElement> GetEnumerator()
		{
			return new ArrayListEnumerator(this);
		}

		protected override TElement IndexedElement(int index)
		{
			return elements[index];
		}

		protected override VersioningList<TElement> RemoveIndexedElement(int index)
		{
			if (elements.Length == 1)
			{
				return new EmptyVersioningList();
			}
			int num = 0;
			TElement[] array = new TElement[elements.Length - 1];
			for (int i = 0; i < elements.Length; i++)
			{
				if (i != index)
				{
					array[num++] = elements[i];
				}
			}
			return new ArrayVersioningList(array);
		}
	}

	internal sealed class ArrayListEnumerator : IEnumerator<TElement>, IEnumerator, IDisposable
	{
		private readonly ArrayVersioningList array;

		private int index;

		public TElement Current
		{
			get
			{
				if (index <= array.Count)
				{
					return array.ElementAt(index - 1);
				}
				return default(TElement);
			}
		}

		object IEnumerator.Current => Current;

		public ArrayListEnumerator(ArrayVersioningList array)
		{
			this.array = array;
		}

		public void Dispose()
		{
		}

		public bool MoveNext()
		{
			int count = array.Count;
			if (index <= count)
			{
				index++;
			}
			return index <= count;
		}

		public void Reset()
		{
			index = 0;
		}
	}

	public abstract int Count { get; }

	public TElement this[int index]
	{
		get
		{
			if ((uint)index >= Count)
			{
				throw new IndexOutOfRangeException();
			}
			return IndexedElement(index);
		}
	}

	public static VersioningList<TElement> Create()
	{
		return new EmptyVersioningList();
	}

	public abstract VersioningList<TElement> Add(TElement value);

	public VersioningList<TElement> RemoveAt(int index)
	{
		if ((uint)index >= Count)
		{
			throw new IndexOutOfRangeException();
		}
		return RemoveIndexedElement(index);
	}

	public abstract IEnumerator<TElement> GetEnumerator();

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	protected abstract TElement IndexedElement(int index);

	protected abstract VersioningList<TElement> RemoveIndexedElement(int index);
}
