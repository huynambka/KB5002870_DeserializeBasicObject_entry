using System;
using System.Collections.Generic;
using System.Linq;

namespace Cobalt.Base.Collections;

public class SimpleDelayLoadedList<TElement, TId> : IDelayLoadedList<TElement, TId> where TElement : class, IObjectWithId<TId> where TId : IEquatable<TId>
{
	private struct ElementAccessor : IDelayLoadedListElementAccessor<TElement, TId>
	{
		private readonly int _index;

		private readonly List<object> _list;

		public TId Id
		{
			get
			{
				TElement val = _list[_index] as TElement;
				if (val != null)
				{
					return val.Id;
				}
				return (TId)_list[_index];
			}
		}

		public TElement LoadedElement => _list[_index] as TElement;

		public ElementAccessor(List<object> list, int index)
		{
			_list = list;
			_index = index;
		}

		public void SetLoaded(TElement loadedElement)
		{
			_list[_index] = loadedElement;
		}
	}

	private readonly List<object> _list;

	public int Count => _list.Count;

	public int CountOfLoaded => _list.Count((object x) => x is TElement);

	public bool AreAllLoaded => _list.All((object x) => x is TElement);

	public IEnumerable<TId> ElementIds
	{
		get
		{
			foreach (object obj in _list)
			{
				TElement element = obj as TElement;
				if (element != null)
				{
					yield return element.Id;
				}
				else
				{
					yield return (TId)obj;
				}
			}
		}
	}

	public IEnumerable<TElement> LoadedElements => _list.OfType<TElement>();

	public SimpleDelayLoadedList()
	{
		_list = new List<object>();
	}

	public SimpleDelayLoadedList(IEnumerable<TId> ids)
	{
		_list = new List<object>((ids != null) ? ids.Cast<object>() : Enumerable.Empty<object>());
	}

	public SimpleDelayLoadedList(IEnumerable<TElement> elements)
	{
		_list = new List<object>((elements != null) ? ((IEnumerable<object>)elements) : Enumerable.Empty<object>());
	}

	private SimpleDelayLoadedList(SimpleDelayLoadedList<TElement, TId> source)
	{
		_list = new List<object>(source._list);
	}

	public void Init()
	{
	}

	public void Init(IEnumerable<TId> ids)
	{
		if (_list.Count != 0)
		{
			throw new InvalidOperationException("List must be empty");
		}
		if (ids != null)
		{
			_list.AddRange(ids.Cast<object>());
		}
	}

	public void Init(IEnumerable<TElement> elements)
	{
		if (_list.Count != 0)
		{
			throw new InvalidOperationException("List must be empty");
		}
		if (elements != null)
		{
			_list.AddRange(elements);
		}
	}

	public IDelayLoadedListElementAccessor<TElement, TId> GetAccessor(int index)
	{
		return new ElementAccessor(_list, index);
	}

	public IEnumerable<IDelayLoadedListElementAccessor<TElement, TId>> GetAccessors()
	{
		for (int i = 0; i < _list.Count; i = checked(i + 1))
		{
			yield return new ElementAccessor(_list, i);
		}
	}

	public int IndexOf(TId id1)
	{
		int num = 0;
		foreach (object item in _list)
		{
			if (item is TId)
			{
				if (EqualityComparer<TId>.Default.Equals((TId)item, id1))
				{
					return num;
				}
			}
			else
			{
				EqualityComparer<TId> equalityComparer = EqualityComparer<TId>.Default;
				TElement val = (TElement)item;
				if (equalityComparer.Equals(val.Id, id1))
				{
					return num;
				}
			}
			num = checked(num + 1);
		}
		return -1;
	}

	public int IndexOf(TElement element)
	{
		int result = 0;
		foreach (object item in _list)
		{
			if (object.ReferenceEquals(item, element))
			{
				return result;
			}
		}
		return -1;
	}

	public TId GetElementId(int index)
	{
		if (_list[index] is TId)
		{
			return (TId)_list[index];
		}
		TElement val = (TElement)_list[index];
		return val.Id;
	}

	public TElement GetLoadedElement(int index)
	{
		if (!(_list[index] is TElement result))
		{
			throw new InvalidOperationException("Element is not loaded");
		}
		return result;
	}

	public bool IsLoaded(int index)
	{
		return _list[index] is TElement;
	}

	public void SetLoaded(int index, TElement element)
	{
		if (IsLoaded(index))
		{
			throw new InvalidOperationException("Element is already loaded");
		}
		if (!EqualityComparer<TId>.Default.Equals(element.Id, (TId)_list[index]))
		{
			throw new InvalidOperationException("Invalid element id for this index");
		}
		_list[index] = element;
	}

	public void SetElement(int index, TElement element)
	{
		_list[index] = element;
	}

	void IDelayLoadedList<TElement, TId>.Add(TElement element)
	{
		_list.Add(element);
	}

	public void Add(TId id)
	{
		_list.Add(id);
	}

	public void Insert(int index, TElement element)
	{
		_list.Insert(index, element);
	}

	public void Insert(int index, TId id)
	{
		_list.Insert(index, id);
	}

	public void RemoveAt(int index)
	{
		_list.RemoveAt(index);
	}

	public void RemoveRange(int index, int count)
	{
		_list.RemoveRange(index, count);
	}

	public IDelayLoadedList<TElement, TId> Clone()
	{
		return new SimpleDelayLoadedList<TElement, TId>(this);
	}
}
