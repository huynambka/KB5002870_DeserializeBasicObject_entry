using System;
using System.Collections.Generic;
using System.Linq;

namespace Cobalt.Base.Collections;

public static class EnumerableExtensions
{
	public static bool TryFindFirst<TItem>(this IEnumerable<TItem> enumerable, Predicate<TItem> predicate, out TItem found)
	{
		foreach (TItem item in enumerable)
		{
			if (predicate(item))
			{
				found = item;
				return true;
			}
		}
		found = default(TItem);
		return false;
	}

	public static bool TryFindFirst<TItem>(this IEnumerable<TItem> enumerable, Predicate<TItem> predicate, out TItem found, out int foundIndex)
	{
		foundIndex = 0;
		checked
		{
			foreach (TItem item in enumerable)
			{
				if (predicate(item))
				{
					found = item;
					return true;
				}
				foundIndex++;
			}
			found = default(TItem);
			foundIndex = -1;
			return false;
		}
	}

	public static IEnumerable<TItem> EnsureSorted<TItem, TException>(this IEnumerable<TItem> enumerable, bool allowDuplicates, IComparer<TItem> comparer = null) where TException : Exception, new()
	{
		int compareValue = (allowDuplicates ? 1 : 0);
		comparer = comparer ?? Comparer<TItem>.Default;
		TItem previous = default(TItem);
		bool first = true;
		foreach (TItem item in enumerable)
		{
			if (!first && comparer.Compare(previous, item) >= compareValue)
			{
				throw new TException();
			}
			yield return item;
			first = false;
		}
	}

	public static bool SequenceEqual<T>(this IEnumerable<T> s1, params T[] s2)
	{
		return Enumerable.SequenceEqual(s1, s2);
	}

	public static T Single<T>(this IEnumerable<T> enumerable, ErrorValue errorValue)
	{
		try
		{
			return enumerable.Single();
		}
		catch (InvalidOperationException)
		{
			throw new ErrorExceptionTag(33568221u, errorValue);
		}
	}

	public static T Single<T>(this IEnumerable<T> enumerable, Func<T, bool> predicate, ErrorValue errorValue)
	{
		try
		{
			return enumerable.Single(predicate);
		}
		catch (InvalidOperationException)
		{
			throw new ErrorExceptionTag(33568222u, errorValue);
		}
	}

	public static T SingleOrDefault<T>(this IEnumerable<T> enumerable, ErrorValue errorValue)
	{
		try
		{
			return enumerable.SingleOrDefault();
		}
		catch (InvalidOperationException)
		{
			throw new ErrorExceptionTag(33568223u, errorValue);
		}
	}

	public static T SingleOrDefault<T>(this IEnumerable<T> enumerable, Func<T, bool> predicate, ErrorValue errorValue)
	{
		try
		{
			return enumerable.SingleOrDefault(predicate);
		}
		catch (InvalidOperationException)
		{
			throw new ErrorExceptionTag(33568224u, errorValue);
		}
	}

	public static bool IsSorted<T>(this IEnumerable<T> enumerable) where T : IComparable<T>
	{
		using IEnumerator<T> enumerator = enumerable.GetEnumerator();
		if (enumerator.MoveNext())
		{
			T current = enumerator.Current;
			while (enumerator.MoveNext())
			{
				T current2 = enumerator.Current;
				if (current.CompareTo(current2) > 0)
				{
					return false;
				}
				current = enumerator.Current;
			}
		}
		return true;
	}

	public static bool IsSorted<T>(this IEnumerable<T> enumerable, IComparer<T> comparer)
	{
		using IEnumerator<T> enumerator = enumerable.GetEnumerator();
		if (enumerator.MoveNext())
		{
			T current = enumerator.Current;
			while (enumerator.MoveNext())
			{
				if (comparer.Compare(current, enumerator.Current) > 0)
				{
					return false;
				}
				current = enumerator.Current;
			}
		}
		return true;
	}

	public static bool AreAllElementsTheSame<T>(this IEnumerable<T> sequence, out T value, IEqualityComparer<T> equalityComparer = null)
	{
		equalityComparer = equalityComparer ?? EqualityComparer<T>.Default;
		T val = default(T);
		bool flag = true;
		foreach (T item in sequence)
		{
			if (flag)
			{
				val = item;
				flag = false;
			}
			else if (!equalityComparer.Equals(val, item))
			{
				value = default(T);
				return false;
			}
		}
		value = val;
		return true;
	}

	public static IEnumerable<T> AsEnumerable<T>(this T item)
	{
		if (item != null)
		{
			yield return item;
		}
	}

	public static IEnumerable<T> WhereNotNull<T>(this IEnumerable<T> collection) where T : class
	{
		return collection.Where((T x) => x != null);
	}

	public static IEnumerable<TBase> OfType<TBase, T1, T2>(this IEnumerable<object> collection) where T1 : TBase where T2 : TBase
	{
		foreach (object item in collection)
		{
			if (item != null && (item.GetType() == typeof(T1) || item.GetType() == typeof(T2)))
			{
				yield return (TBase)item;
			}
		}
	}

	public static bool FindFirst<TSource>(this IEnumerable<TSource> source, out TSource found, Func<TSource, bool> predicate)
	{
		foreach (TSource item in source)
		{
			if (predicate(item))
			{
				found = item;
				return true;
			}
		}
		found = default(TSource);
		return false;
	}

	public static int IndexOf<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
	{
		int num = 0;
		foreach (TSource item in source)
		{
			if (predicate(item))
			{
				return num;
			}
			num = checked(num + 1);
		}
		return -1;
	}
}
