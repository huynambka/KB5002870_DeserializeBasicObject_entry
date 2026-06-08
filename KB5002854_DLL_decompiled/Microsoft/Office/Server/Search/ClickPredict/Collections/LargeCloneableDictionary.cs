using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Server.Search.ClickPredict.Collections;

public class LargeCloneableDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, ICloneable<LargeCloneableDictionary<TKey, TValue>>
{
	private class Collection<T> : ICollection<T>, IEnumerable<T>, IEnumerable
	{
		private IEnumerable<T> values;

		private int count;

		public int Count => count;

		public bool IsReadOnly => true;

		public Collection(IEnumerable<T> values, int count)
		{
			this.values = values;
			this.count = count;
		}

		public void Add(T item)
		{
			throw new NotSupportedException();
		}

		public void Clear()
		{
			throw new NotSupportedException();
		}

		public bool Contains(T item)
		{
			throw new NotSupportedException();
		}

		public void CopyTo(T[] array, int arrayIndex)
		{
			int num = arrayIndex;
			foreach (T value in values)
			{
				array[num] = value;
				num++;
			}
		}

		public bool Remove(T item)
		{
			throw new NotSupportedException();
		}

		public IEnumerator<T> GetEnumerator()
		{
			return values.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return values.GetEnumerator();
		}
	}

	private int bagCount;

	public CloneableDictionary<TKey, TValue>[] Bags { get; private set; }

	public ICollection<TKey> Keys => new Collection<TKey>(Bags.SelectMany((CloneableDictionary<TKey, TValue> bag) => bag.Keys), Count);

	public ICollection<TValue> Values => new Collection<TValue>(Bags.SelectMany((CloneableDictionary<TKey, TValue> bag) => bag.Values), Count);

	public TValue this[TKey key]
	{
		get
		{
			int num = Math.Abs(key.GetHashCode() % bagCount);
			return Bags[num][key];
		}
		set
		{
			int num = Math.Abs(key.GetHashCode() % bagCount);
			Bags[num][key] = value;
		}
	}

	public int Count => Bags.Sum((CloneableDictionary<TKey, TValue> bag) => bag.Count);

	public bool IsReadOnly => false;

	public LargeCloneableDictionary(CloneableDictionary<TKey, TValue>[] bags)
	{
		if (bags.Length < 1)
		{
			throw new ArgumentException("Number of bags must be at least 1.", "bags");
		}
		Bags = bags;
		bagCount = Bags.Length;
	}

	public LargeCloneableDictionary(int bagCount, Converter<TValue, TValue> valueCopier)
	{
		if (bagCount < 1)
		{
			throw new ArgumentException("Number of bags must be at least 1.", "bagCount");
		}
		Bags = new CloneableDictionary<TKey, TValue>[bagCount];
		this.bagCount = Bags.Length;
		for (int i = 0; i < Bags.Length; i++)
		{
			Bags[i] = new CloneableDictionary<TKey, TValue>(valueCopier);
		}
	}

	public LargeCloneableDictionary(int bagCount)
		: this(bagCount, (Converter<TValue, TValue>)((TValue x) => x))
	{
	}

	public LargeCloneableDictionary(Converter<TValue, TValue> valueCopier)
		: this(8, valueCopier)
	{
	}

	public LargeCloneableDictionary()
		: this(8)
	{
	}

	public void Add(TKey key, TValue value)
	{
		int num = Math.Abs(key.GetHashCode() % bagCount);
		Bags[num].Add(key, value);
	}

	public bool ContainsKey(TKey key)
	{
		int num = Math.Abs(key.GetHashCode() % bagCount);
		return Bags[num].ContainsKey(key);
	}

	public bool Remove(TKey key)
	{
		int num = Math.Abs(key.GetHashCode() % bagCount);
		return Bags[num].Remove(key);
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		int num = Math.Abs(key.GetHashCode() % bagCount);
		return Bags[num].TryGetValue(key, out value);
	}

	public void Add(KeyValuePair<TKey, TValue> item)
	{
		int num = Math.Abs(item.Key.GetHashCode() % bagCount);
		((ICollection<KeyValuePair<TKey, TValue>>)Bags[num]).Add(item);
	}

	public void Clear()
	{
		CloneableDictionary<TKey, TValue>[] bags = Bags;
		foreach (CloneableDictionary<TKey, TValue> cloneableDictionary in bags)
		{
			cloneableDictionary.Clear();
		}
	}

	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		int num = Math.Abs(item.Key.GetHashCode() % bagCount);
		return ((ICollection<KeyValuePair<TKey, TValue>>)Bags[num]).Contains(item);
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		int num = arrayIndex;
		foreach (KeyValuePair<TKey, TValue> item in Bags.SelectMany((CloneableDictionary<TKey, TValue> bag) => bag))
		{
			array[num] = item;
			num++;
		}
	}

	public bool Remove(KeyValuePair<TKey, TValue> item)
	{
		int num = Math.Abs(item.Key.GetHashCode() % bagCount);
		return ((ICollection<KeyValuePair<TKey, TValue>>)Bags[num]).Remove(item);
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return Bags.SelectMany((CloneableDictionary<TKey, TValue> bag) => bag).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return Bags.SelectMany((CloneableDictionary<TKey, TValue> bag) => bag).GetEnumerator();
	}

	public LargeCloneableDictionary<TKey, TValue> Clone()
	{
		CloneableDictionary<TKey, TValue>[] bags = Bags.Select((CloneableDictionary<TKey, TValue> bag) => bag.Clone()).ToArray();
		return new LargeCloneableDictionary<TKey, TValue>(bags);
	}
}
