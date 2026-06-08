using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace Cobalt.Base.Collections;

public static class ListExtensions
{
	public delegate int Compare<in TElement, in TFind>(TElement element, TFind value);

	private sealed class SelectImpl<TSource, TResult> : ListBase<TResult>
	{
		private readonly IList<TSource> _list;

		private readonly Func<TSource, TResult> _selector;

		public override int Count => _list.Count;

		public override TResult this[int index]
		{
			get
			{
				return _selector(_list[index]);
			}
			set
			{
				throw new NotSupportedException("Collection is R/O");
			}
		}

		public SelectImpl(IList<TSource> list, Func<TSource, TResult> selector)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			_list = list;
			_selector = selector;
		}

		public override IEnumerator<TResult> GetEnumerator()
		{
			return _list.Select(_selector).GetEnumerator();
		}
	}

	private sealed class SelectManyImpl<TSource, TResult> : ListBase<TResult>
	{
		private readonly IList<TSource> _list;

		private readonly Func<TSource, IList<TResult>> _selector;

		public override int Count => _list.Aggregate(0, (int acc, TSource list) => checked(acc + _selector(list).Count));

		public override TResult this[int index]
		{
			get
			{
				int num = 0;
				checked
				{
					foreach (IList<TResult> item in _list.Select((TSource x) => _selector(x)))
					{
						if (index >= num && index < num + item.Count)
						{
							return item[index - num];
						}
						num += item.Count;
					}
					throw new IndexOutOfRangeException();
				}
			}
			set
			{
				throw new NotSupportedException("Collection is R/O");
			}
		}

		public SelectManyImpl(IList<TSource> list, Func<TSource, IList<TResult>> selector)
		{
			_list = list;
			_selector = selector;
		}

		public override IEnumerator<TResult> GetEnumerator()
		{
			return _list.SelectMany(_selector).GetEnumerator();
		}
	}

	private sealed class CastImpl<TSource, TResult> : ListBase<TResult>
	{
		private readonly IList<TSource> _list;

		public override int Count => _list.Count;

		public override TResult this[int index]
		{
			get
			{
				return (TResult)(object)_list[index];
			}
			set
			{
				throw new NotSupportedException("Collection is R/O");
			}
		}

		public CastImpl(IList<TSource> list)
		{
			_list = list;
		}

		public override IEnumerator<TResult> GetEnumerator()
		{
			return _list.Cast<TResult>().GetEnumerator();
		}
	}

	private sealed class ConcatImpl<TSource> : ListBase<TSource>
	{
		private readonly IList<TSource> _first;

		private readonly IList<TSource>[] _concat;

		public override int Count => checked(_first.Count + _concat.Aggregate(0, (int acc, IList<TSource> col) => acc + col.Count));

		public override TSource this[int index]
		{
			get
			{
				if (index < _first.Count)
				{
					return _first[index];
				}
				checked
				{
					index -= _first.Count;
					IList<TSource>[] concat = _concat;
					foreach (IList<TSource> list in concat)
					{
						if (index < list.Count)
						{
							return list[index];
						}
						index -= list.Count;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
			set
			{
				throw new NotSupportedException("Collection is R/O");
			}
		}

		public ConcatImpl(IList<TSource> first, IList<TSource>[] concat)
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
			foreach (TSource item2 in _concat.SelectMany((IList<TSource> collection) => collection))
			{
				yield return item2;
			}
		}
	}

	public static int BinarySearch<T>(this IList<T> list, T key)
	{
		int num = 0;
		checked
		{
			int num2 = list.Count - 1;
			while (num <= num2)
			{
				int num3 = num + (num2 - num >> 1);
				int num4 = Comparer<T>.Default.Compare(list[num3], key);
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

	public static int BinarySearch<TElement, TFind>(this IList<TElement> list, TFind key, Compare<TElement, TFind> comparer)
	{
		int num = 0;
		checked
		{
			int num2 = list.Count - 1;
			while (num <= num2)
			{
				int num3 = num + (num2 - num >> 1);
				int num4 = comparer(list[num3], key);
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

	public static int BinarySearch<T>(this IImmutableList<T> list, T key)
	{
		int num = 0;
		checked
		{
			int num2 = ((IReadOnlyCollection<T>)list).Count - 1;
			while (num <= num2)
			{
				int num3 = num + (num2 - num >> 1);
				int num4 = Comparer<T>.Default.Compare(((IReadOnlyList<T>)list)[num3], key);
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

	public static TValue Remove<TValue>(this IList<TValue> list, Func<TValue, bool> predicate)
	{
		int num = 0;
		foreach (TValue item in list)
		{
			if (predicate(item))
			{
				list.RemoveAt(num);
				return item;
			}
			num = checked(num + 1);
		}
		return default(TValue);
	}

	public static bool TryRemove<TValue>(this IList<TValue> list, Func<TValue, bool> predicate)
	{
		int num = 0;
		foreach (TValue item in list)
		{
			if (predicate(item))
			{
				list.RemoveAt(num);
				return true;
			}
			num = checked(num + 1);
		}
		return false;
	}

	public static bool TryRemove<TValue>(this IList<TValue> list, Func<TValue, bool> predicate, out TValue removed)
	{
		int num = 0;
		foreach (TValue item in list)
		{
			if (predicate(item))
			{
				list.RemoveAt(num);
				removed = item;
				return true;
			}
			num = checked(num + 1);
		}
		removed = default(TValue);
		return false;
	}

	public static IList<TSource> AsReadOnlyList<TSource>(this IList<TSource> list)
	{
		return new ReadOnlyList<TSource>(list);
	}

	public static IList<TResult> SelectList<TSource, TResult>(this IList<TSource> list, Func<TSource, TResult> selector)
	{
		return new SelectImpl<TSource, TResult>(list, selector);
	}

	public static IList<TResult> SelectManyList<TSource, TResult>(this IList<TSource> list, Func<TSource, IList<TResult>> selector)
	{
		return new SelectManyImpl<TSource, TResult>(list, selector);
	}

	public static IList<TResult> CastList<TSource, TResult>(this IList<TSource> list)
	{
		return new CastImpl<TSource, TResult>(list);
	}

	public static IList<TSource> ConcatList<TSource>(this IList<TSource> first, params IList<TSource>[] others)
	{
		return new ConcatImpl<TSource>(first, others);
	}
}
