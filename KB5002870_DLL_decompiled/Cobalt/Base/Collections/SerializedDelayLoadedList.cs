using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Cobalt.Base.IO;

namespace Cobalt.Base.Collections;

public class SerializedDelayLoadedList<TElement, TId> : IDelayLoadedList<TElement, TId> where TElement : class, IObjectWithId<TId> where TId : IEquatable<TId>
{
	private struct ElementAccessor : IDelayLoadedListElementAccessor<TElement, TId>
	{
		private readonly SerializedDelayLoadedList<TElement, TId> _list;

		private readonly int _index;

		private readonly int _listChangeCount;

		public TId Id
		{
			get
			{
				if (_listChangeCount != _list._changeCount)
				{
					throw new InvalidOperationException("Collection was modified; enumeration operation may not execute");
				}
				return _list._elementIds[_index];
			}
		}

		public TElement LoadedElement
		{
			get
			{
				if (_listChangeCount != _list._changeCount)
				{
					throw new InvalidOperationException("Collection was modified; enumeration operation may not execute");
				}
				return _list._loadedElements[_index];
			}
		}

		public ElementAccessor(SerializedDelayLoadedList<TElement, TId> list, int index)
		{
			_list = list;
			_index = index;
			_listChangeCount = _list._changeCount;
		}

		public void SetLoaded(TElement loadedElement)
		{
			if (_listChangeCount != _list._changeCount)
			{
				throw new InvalidOperationException("Collection was modified; enumeration operation may not execute");
			}
			_list.SetLoaded(_index, loadedElement);
		}
	}

	private readonly SerializedArray<TId> _elementIds;

	private readonly List<TElement> _loadedElements;

	private int _changeCount;

	public int Count => _elementIds.Count;

	public int CountOfLoaded => _loadedElements.Count((TElement x) => x != null);

	public bool AreAllLoaded => _loadedElements.Count == CountOfLoaded;

	public IEnumerable<TId> ElementIds => _elementIds;

	public IEnumerable<TElement> LoadedElements => _loadedElements.WhereNotNull();

	public SerializedDelayLoadedList(int entrySize)
	{
		_elementIds = new SerializedArray<TId>(entrySize, null);
		_loadedElements = new List<TElement>();
	}

	public SerializedDelayLoadedList(int entrySize, Atom data)
	{
		_elementIds = new SerializedArray<TId>(entrySize, data, null);
		_loadedElements = new List<TElement>(Enumerable.Repeat<TElement>(null, _elementIds.Count));
	}

	public SerializedDelayLoadedList(int entrySize, IEnumerable<TId> ids)
	{
		_elementIds = new SerializedArray<TId>(entrySize, ids, null);
		_loadedElements = new List<TElement>(Enumerable.Repeat<TElement>(null, _elementIds.Count));
	}

	private SerializedDelayLoadedList(SerializedDelayLoadedList<TElement, TId> source)
	{
		_elementIds = source._elementIds.Clone();
		_loadedElements = source._loadedElements.ToList();
	}

	public IDelayLoadedListElementAccessor<TElement, TId> GetAccessor(int index)
	{
		return new ElementAccessor(this, index);
	}

	public IEnumerable<IDelayLoadedListElementAccessor<TElement, TId>> GetAccessors()
	{
		for (int i = 0; i < _elementIds.Count; i = checked(i + 1))
		{
			yield return new ElementAccessor(this, i);
		}
	}

	public int IndexOf(TId id)
	{
		return _elementIds.IndexOf(id);
	}

	public int IndexOf(TElement element)
	{
		return _loadedElements.IndexOf(element);
	}

	public TId GetElementId(int index)
	{
		return _elementIds[index];
	}

	public TElement GetLoadedElement(int index)
	{
		if (_loadedElements[index] == null)
		{
			throw new InvalidOperationException("Element is not loaded");
		}
		return _loadedElements[index];
	}

	public bool IsLoaded(int index)
	{
		return _loadedElements[index] != null;
	}

	public void SetLoaded(int index, TElement element)
	{
		if (_loadedElements[index] != null)
		{
			throw new InvalidOperationException("Element is already loaded");
		}
		if (!EqualityComparer<TId>.Default.Equals(element.Id, _elementIds[index]))
		{
			throw new InvalidOperationException("Invalid element id for this index");
		}
		_loadedElements[index] = element;
	}

	public void SetElement(int index, TElement element)
	{
		_loadedElements[index] = element;
		_elementIds[index] = element.Id;
	}

	public void Add(TElement element)
	{
		_loadedElements.Add(element);
		_elementIds.Add(element.Id);
		checked
		{
			_changeCount++;
		}
	}

	public void Add(TId id)
	{
		_loadedElements.Add(null);
		_elementIds.Add(id);
		checked
		{
			_changeCount++;
		}
	}

	public void Insert(int index, TElement element)
	{
		_loadedElements.Insert(index, element);
		_elementIds.Insert(index, element.Id);
		checked
		{
			_changeCount++;
		}
	}

	public void Insert(int index, TId id)
	{
		_loadedElements.Insert(index, null);
		_elementIds.Insert(index, id);
		checked
		{
			_changeCount++;
		}
	}

	public void RemoveAt(int index)
	{
		_loadedElements.RemoveAt(index);
		_elementIds.RemoveAt(index);
		checked
		{
			_changeCount++;
		}
	}

	public void RemoveRange(int index, int count)
	{
		_loadedElements.RemoveRange(index, count);
		_elementIds.RemoveRange(index, count);
		checked
		{
			_changeCount++;
		}
	}

	public IDelayLoadedList<TElement, TId> Clone()
	{
		return new SerializedDelayLoadedList<TElement, TId>(this);
	}

	public Atom Serialize()
	{
		return _elementIds.Serialize();
	}

	[Conditional("DEBUG")]
	private void AssertInvariants()
	{
	}
}
