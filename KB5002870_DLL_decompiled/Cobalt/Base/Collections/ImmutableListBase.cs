using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;

namespace Cobalt.Base.Collections;

public abstract class ImmutableListBase<T> : IImmutableList<T>, IReadOnlyList<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
{
	public abstract int Count { get; }

	public abstract T this[int index] { get; }

	public abstract IEnumerator<T> GetEnumerator();

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public IImmutableList<T> Clear()
	{
		throw new NotSupportedException();
	}

	public abstract int IndexOf(T item, int index, int count, IEqualityComparer<T> equalityComparer);

	public abstract int LastIndexOf(T item, int index, int count, IEqualityComparer<T> equalityComparer);

	public IImmutableList<T> Add(T value)
	{
		throw new NotSupportedException();
	}

	public IImmutableList<T> AddRange(IEnumerable<T> items)
	{
		throw new NotSupportedException();
	}

	public IImmutableList<T> Insert(int index, T element)
	{
		throw new NotSupportedException();
	}

	public IImmutableList<T> InsertRange(int index, IEnumerable<T> items)
	{
		throw new NotSupportedException();
	}

	public IImmutableList<T> Remove(T value, IEqualityComparer<T> equalityComparer)
	{
		throw new NotSupportedException();
	}

	public IImmutableList<T> RemoveAll(Predicate<T> match)
	{
		throw new NotSupportedException();
	}

	public IImmutableList<T> RemoveRange(IEnumerable<T> items, IEqualityComparer<T> equalityComparer)
	{
		throw new NotSupportedException();
	}

	public IImmutableList<T> RemoveRange(int index, int count)
	{
		throw new NotSupportedException();
	}

	public IImmutableList<T> RemoveAt(int index)
	{
		throw new NotSupportedException();
	}

	public IImmutableList<T> SetItem(int index, T value)
	{
		throw new NotSupportedException();
	}

	public IImmutableList<T> Replace(T oldValue, T newValue, IEqualityComparer<T> equalityComparer)
	{
		throw new NotSupportedException();
	}
}
