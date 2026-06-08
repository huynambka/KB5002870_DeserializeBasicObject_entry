using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Cobalt.Base.Collections;

public static class CollectionExtensions
{
	private abstract class CollectionBase<TResult> : ICollection<TResult>, IEnumerable<TResult>, IEnumerable
	{
		public abstract int Count { get; }

		public bool IsReadOnly => true;

		public abstract IEnumerator<TResult> GetEnumerator();

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public void Add(TResult item)
		{
			throw new NotSupportedException("Collection is R/O");
		}

		public void Clear()
		{
			throw new NotSupportedException("Collection is R/O");
		}

		public bool Contains(TResult item)
		{
			return this.Any((TResult iter) => EqualityComparer<TResult>.Default.Equals(iter, item));
		}

		public void CopyTo(TResult[] array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (arrayIndex < 0)
			{
				throw new ArgumentOutOfRangeException("arrayIndex");
			}
			checked
			{
				if (arrayIndex + Count > array.Length)
				{
					throw new ArgumentException();
				}
				using IEnumerator<TResult> enumerator = GetEnumerator();
				while (enumerator.MoveNext())
				{
					TResult current = enumerator.Current;
					array[arrayIndex++] = current;
				}
			}
		}

		public bool Remove(TResult item)
		{
			throw new NotSupportedException("Collection is R/O");
		}
	}

	private sealed class ReadOnlyImpl<TSource> : CollectionBase<TSource>
	{
		private readonly ICollection<TSource> _collection;

		public override int Count => _collection.Count;

		public ReadOnlyImpl(ICollection<TSource> collection)
		{
			_collection = collection;
		}

		public override IEnumerator<TSource> GetEnumerator()
		{
			return _collection.GetEnumerator();
		}
	}

	private sealed class SelectImpl<TSource, TResult> : CollectionBase<TResult>
	{
		private readonly ICollection<TSource> _collection;

		private readonly Func<TSource, TResult> _selector;

		public override int Count => _collection.Count;

		public SelectImpl(ICollection<TSource> collection, Func<TSource, TResult> selector)
		{
			_collection = collection;
			_selector = selector;
		}

		public override IEnumerator<TResult> GetEnumerator()
		{
			return _collection.Select(_selector).GetEnumerator();
		}
	}

	private sealed class CastImpl<TSource, TResult> : CollectionBase<TResult>
	{
		private readonly ICollection<TSource> _collection;

		public override int Count => _collection.Count;

		public CastImpl(ICollection<TSource> collection)
		{
			_collection = collection;
		}

		public override IEnumerator<TResult> GetEnumerator()
		{
			return _collection.Cast<TResult>().GetEnumerator();
		}
	}

	private sealed class ConcatImpl<TSource> : CollectionBase<TSource>
	{
		private readonly ICollection<TSource> _first;

		private readonly ICollection<TSource>[] _concat;

		public override int Count => checked(_first.Count + _concat.Aggregate(0, (int acc, ICollection<TSource> col) => acc + col.Count));

		public ConcatImpl(ICollection<TSource> first, ICollection<TSource>[] concat)
		{
			_first = first;
			_concat = concat;
		}

		public override IEnumerator<TSource> GetEnumerator()
		{
			foreach (TSource item in _first)
			{
				yield return item;
			}
			foreach (TSource item2 in _concat.SelectMany((ICollection<TSource> collection) => collection))
			{
				yield return item2;
			}
		}
	}

	public static ICollection<TSource> AsReadOnlyCollection<TSource>(this ICollection<TSource> collection)
	{
		return new ReadOnlyImpl<TSource>(collection);
	}

	public static ICollection<TResult> SelectCollection<TSource, TResult>(this ICollection<TSource> collection, Func<TSource, TResult> selector)
	{
		return new SelectImpl<TSource, TResult>(collection, selector);
	}

	public static ICollection<TResult> CastCollection<TSource, TResult>(this ICollection<TSource> collection)
	{
		return new CastImpl<TSource, TResult>(collection);
	}

	public static ICollection<TSource> ConcatCollection<TSource>(this ICollection<TSource> first, params ICollection<TSource>[] others)
	{
		return new ConcatImpl<TSource>(first, others);
	}
}
