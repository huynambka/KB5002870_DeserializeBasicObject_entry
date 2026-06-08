using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Validation;

namespace System.Collections.Immutable;

internal static class ImmutableExtensions
{
	private class ListOfTWrapper<T> : IOrderedCollection<T>, IEnumerable<T>, IEnumerable
	{
		private readonly IList<T> _collection;

		public int Count => _collection.Count;

		public T this[int index] => _collection[index];

		internal ListOfTWrapper(IList<T> collection)
		{
			Requires.NotNull(collection, "collection");
			_collection = collection;
		}

		public IEnumerator<T> GetEnumerator()
		{
			return _collection.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	private class FallbackWrapper<T> : IOrderedCollection<T>, IEnumerable<T>, IEnumerable
	{
		private readonly IEnumerable<T> _sequence;

		private IList<T> _collection;

		public int Count
		{
			get
			{
				if (_collection == null)
				{
					if (_sequence.TryGetCount(out var count))
					{
						return count;
					}
					_collection = _sequence.ToArray();
				}
				return _collection.Count;
			}
		}

		public T this[int index]
		{
			get
			{
				if (_collection == null)
				{
					_collection = _sequence.ToArray();
				}
				return _collection[index];
			}
		}

		internal FallbackWrapper(IEnumerable<T> sequence)
		{
			Requires.NotNull(sequence, "sequence");
			_sequence = sequence;
		}

		public IEnumerator<T> GetEnumerator()
		{
			return _sequence.GetEnumerator();
		}

		[ExcludeFromCodeCoverage]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	internal static bool TryGetCount<T>(this IEnumerable<T> sequence, out int count)
	{
		return ((IEnumerable)sequence).TryGetCount<T>(out count);
	}

	internal static bool TryGetCount<T>(this IEnumerable sequence, out int count)
	{
		if (sequence is ICollection collection)
		{
			count = collection.Count;
			return true;
		}
		if (sequence is ICollection<T> collection2)
		{
			count = collection2.Count;
			return true;
		}
		if (sequence is IReadOnlyCollection<T> readOnlyCollection)
		{
			count = readOnlyCollection.Count;
			return true;
		}
		count = 0;
		return false;
	}

	internal static int GetCount<T>(ref IEnumerable<T> sequence)
	{
		if (!sequence.TryGetCount(out var count))
		{
			List<T> list = sequence.ToList();
			count = list.Count;
			sequence = list;
		}
		return count;
	}

	internal static T[] ToArray<T>(this IEnumerable<T> sequence, int count)
	{
		Requires.NotNull(sequence, "sequence");
		Requires.Range(count >= 0, "count");
		T[] array = new T[count];
		int num = 0;
		foreach (T item in sequence)
		{
			Requires.Argument(num < count);
			array[num++] = item;
		}
		Requires.Argument(num == count);
		return array;
	}

	internal static IOrderedCollection<T> AsOrderedCollection<T>(this IEnumerable<T> sequence)
	{
		Requires.NotNull(sequence, "sequence");
		if (sequence is IOrderedCollection<T> result)
		{
			return result;
		}
		if (sequence is IList<T> collection)
		{
			return new ListOfTWrapper<T>(collection);
		}
		return new FallbackWrapper<T>(sequence);
	}

	internal static void ClearFastWhenEmpty<T>(this Stack<T> stack)
	{
		if (stack.Count > 0)
		{
			stack.Clear();
		}
	}

	internal static DisposableEnumeratorAdapter<T, TEnumerator> GetEnumerableDisposable<T, TEnumerator>(this IEnumerable<T> enumerable) where TEnumerator : struct, IStrongEnumerator<T>, IEnumerator<T>
	{
		Requires.NotNull(enumerable, "enumerable");
		if (enumerable is IStrongEnumerable<T, TEnumerator> strongEnumerable)
		{
			return new DisposableEnumeratorAdapter<T, TEnumerator>(strongEnumerable.GetEnumerator());
		}
		return new DisposableEnumeratorAdapter<T, TEnumerator>(enumerable.GetEnumerator());
	}
}
