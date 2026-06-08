using System;
using System.Collections.Generic;

namespace Cobalt.Base.Collections;

public class ByTypeDelayLoadedList<TElement1, TElementBase, TId> : IByTypeDelayLoadedList<TElementBase, TId>, IDelayLoadedList<TElementBase, TId> where TElement1 : TElementBase where TElementBase : class, IObjectWithId<TId> where TId : IEquatable<TId>
{
	private object _element1;

	public int Count
	{
		get
		{
			int num = 0;
			if (_element1 != null)
			{
				num = checked(num + 1);
			}
			return num;
		}
	}

	public int CountOfLoaded
	{
		get
		{
			int num = 0;
			if (_element1 is TElement1)
			{
				num = checked(num + 1);
			}
			return num;
		}
	}

	public bool AreAllLoaded
	{
		get
		{
			if (_element1 != null)
			{
				return _element1 is TElement1;
			}
			return true;
		}
	}

	public IEnumerable<TId> ElementIds
	{
		get
		{
			if (_element1 != null)
			{
				TElementBase element1 = _element1 as TElementBase;
				if (element1 != null)
				{
					yield return element1.Id;
				}
				else
				{
					yield return (TId)_element1;
				}
			}
		}
	}

	public IEnumerable<TElementBase> LoadedElements
	{
		get
		{
			if (_element1 is TElementBase element1)
			{
				yield return element1;
			}
		}
	}

	private int IndexOfElement1
	{
		get
		{
			if (_element1 == null)
			{
				return -1;
			}
			return 0;
		}
	}

	public ByTypeDelayLoadedList()
	{
	}

	public ByTypeDelayLoadedList(TId elementId1)
	{
		if (!EqualityComparer<TId>.Default.Equals(elementId1, default(TId)))
		{
			_element1 = elementId1;
		}
	}

	public ByTypeDelayLoadedList(IEnumerable<TId> ids, ErrorValue error)
	{
		using IEnumerator<TId> enumerator = ids.GetEnumerator();
		if (enumerator.MoveNext())
		{
			if (EqualityComparer<TId>.Default.Equals(enumerator.Current, default(TId)))
			{
				throw new ErrorExceptionTag(33855303u, error, "Nil id");
			}
			_element1 = enumerator.Current;
		}
		if (enumerator.MoveNext())
		{
			throw new ErrorExceptionTag(33855304u, error, "Too many elements");
		}
	}

	public ByTypeDelayLoadedList(TElement1 element1)
	{
		_element1 = element1;
	}

	public IDelayLoadedListElementAccessor<TElementBase, TId> GetAccessor(int index)
	{
		if (index == IndexOfElement1)
		{
			return new ElementAccessorFromObject<TElementBase, TId>(_element1, delegate(TElementBase loadedElement)
			{
				SetLoaded(IndexOfElement1, loadedElement);
			});
		}
		throw new ArgumentOutOfRangeException();
	}

	public IEnumerable<IDelayLoadedListElementAccessor<TElementBase, TId>> GetAccessors()
	{
		if (_element1 != null)
		{
			yield return new ElementAccessorFromObject<TElementBase, TId>(_element1, delegate(TElementBase loadedElement)
			{
				SetLoaded(0, loadedElement);
			});
		}
	}

	public int IndexOf(TId id)
	{
		if (_element1 != null)
		{
			if (_element1 is TId)
			{
				if (EqualityComparer<TId>.Default.Equals((TId)_element1, id))
				{
					return IndexOfElement1;
				}
			}
			else
			{
				EqualityComparer<TId> equalityComparer = EqualityComparer<TId>.Default;
				TElementBase val = (TElementBase)_element1;
				if (equalityComparer.Equals(val.Id, id))
				{
					return IndexOfElement1;
				}
			}
		}
		return -1;
	}

	public int IndexOf(TElementBase element)
	{
		if (object.ReferenceEquals(_element1, element))
		{
			return IndexOfElement1;
		}
		return -1;
	}

	public TId GetElementId(int index)
	{
		if (index == IndexOfElement1)
		{
			if (_element1 is TId)
			{
				return (TId)_element1;
			}
			TElementBase val = (TElementBase)_element1;
			return val.Id;
		}
		throw new ArgumentOutOfRangeException();
	}

	public TElementBase GetLoadedElement(int index)
	{
		if (index == IndexOfElement1)
		{
			if (!(_element1 is TElementBase result))
			{
				throw new InvalidOperationException("Element is not loaded");
			}
			return result;
		}
		throw new ArgumentOutOfRangeException();
	}

	public bool IsLoaded(int index)
	{
		if (index == IndexOfElement1)
		{
			return _element1 is TElementBase;
		}
		throw new ArgumentOutOfRangeException();
	}

	public void SetLoaded(int index, TElementBase element)
	{
		if (index == IndexOfElement1)
		{
			if (_element1 is TElementBase)
			{
				throw new InvalidOperationException("Element is already loaded");
			}
			if (!EqualityComparer<TId>.Default.Equals(element.Id, (TId)_element1))
			{
				throw new InvalidOperationException("Invalid element id for this index");
			}
			_element1 = element;
			return;
		}
		throw new ArgumentOutOfRangeException();
	}

	public void SetElement(int index, TElementBase element)
	{
		if (index == IndexOfElement1)
		{
			_element1 = element;
		}
		throw new ArgumentOutOfRangeException();
	}

	public void Add(TElementBase element)
	{
		if (Count == 0)
		{
			_element1 = element;
			return;
		}
		throw new InvalidOperationException();
	}

	public void Add(TId id)
	{
		if (Count == 0)
		{
			_element1 = id;
			return;
		}
		throw new InvalidOperationException();
	}

	public void Insert(int index, TElementBase element)
	{
		throw new NotSupportedException();
	}

	public void Insert(int index, TId id)
	{
		throw new NotSupportedException();
	}

	public void RemoveAt(int index)
	{
		throw new NotSupportedException();
	}

	public void RemoveRange(int index, int count)
	{
		throw new NotSupportedException();
	}

	public IDelayLoadedList<TElementBase, TId> Clone()
	{
		throw new NotImplementedException();
	}

	public bool IsElementPresent<TElementType>() where TElementType : TElementBase
	{
		if (typeof(TElementType) == typeof(TElement1))
		{
			return _element1 != null;
		}
		throw new ArgumentOutOfRangeException();
	}

	public TId GetElementId<TElementType>() where TElementType : TElementBase
	{
		if (typeof(TElementType) == typeof(TElement1))
		{
			if (_element1 is TId)
			{
				return (TId)_element1;
			}
			TElementBase val = (TElementBase)_element1;
			return val.Id;
		}
		throw new ArgumentOutOfRangeException();
	}

	public TElementBase GetLoadedElement<TElementType>() where TElementType : TElementBase
	{
		if (typeof(TElementType) == typeof(TElement1))
		{
			if (!(_element1 is TElementBase result))
			{
				throw new InvalidOperationException("Element is not loaded");
			}
			return result;
		}
		throw new ArgumentOutOfRangeException();
	}

	public bool IsLoaded<TElementType>() where TElementType : TElementBase
	{
		if (typeof(TElementType) == typeof(TElement1))
		{
			return _element1 is TElementBase;
		}
		throw new ArgumentOutOfRangeException();
	}

	public void SetLoaded<TElementType>(TElementType element) where TElementType : TElementBase
	{
		if (typeof(TElementType) == typeof(TElement1))
		{
			if (_element1 is TElementBase)
			{
				throw new InvalidOperationException("Element is already loaded");
			}
			_element1 = element;
			return;
		}
		throw new ArgumentOutOfRangeException();
	}

	public void Set<TElementType>(TElementType element) where TElementType : TElementBase
	{
		if (typeof(TElementType) == typeof(TElement1))
		{
			_element1 = element;
			return;
		}
		throw new ArgumentOutOfRangeException();
	}

	public bool Remove<TElementType>() where TElementType : TElementBase
	{
		if (typeof(TElementType) == typeof(TElement1))
		{
			bool result = _element1 != null;
			_element1 = null;
			return result;
		}
		throw new ArgumentOutOfRangeException();
	}
}
public class ByTypeDelayLoadedList<TElement1, TElement2, TElementBase, TId> : IByTypeDelayLoadedList<TElementBase, TId>, IDelayLoadedList<TElementBase, TId> where TElement1 : TElementBase where TElement2 : TElementBase where TElementBase : class, IObjectWithId<TId> where TId : IEquatable<TId>
{
	private object _element1;

	private object _element2;

	public int Count
	{
		get
		{
			int num = 0;
			checked
			{
				if (_element1 != null)
				{
					num++;
				}
				if (_element2 != null)
				{
					num++;
				}
				return num;
			}
		}
	}

	public int CountOfLoaded
	{
		get
		{
			int num = 0;
			checked
			{
				if (_element1 is TElement1)
				{
					num++;
				}
				if (_element2 is TElement2)
				{
					num++;
				}
				return num;
			}
		}
	}

	public bool AreAllLoaded
	{
		get
		{
			if (_element1 == null || _element1 is TElement1)
			{
				if (_element2 != null)
				{
					return _element2 is TElement2;
				}
				return true;
			}
			return false;
		}
	}

	public IEnumerable<TId> ElementIds
	{
		get
		{
			if (_element1 != null)
			{
				TElementBase element1 = _element1 as TElementBase;
				if (element1 != null)
				{
					yield return element1.Id;
				}
				else
				{
					yield return (TId)_element1;
				}
			}
			if (_element2 != null)
			{
				TElementBase element2 = _element2 as TElementBase;
				if (element2 != null)
				{
					yield return element2.Id;
				}
				else
				{
					yield return (TId)_element2;
				}
			}
		}
	}

	public IEnumerable<TElementBase> LoadedElements
	{
		get
		{
			if (_element1 is TElementBase element1)
			{
				yield return element1;
			}
			if (_element2 is TElementBase element2)
			{
				yield return element2;
			}
		}
	}

	private int IndexOfElement1
	{
		get
		{
			if (_element1 == null)
			{
				return -1;
			}
			return 0;
		}
	}

	private int IndexOfElement2
	{
		get
		{
			if (_element2 == null)
			{
				return -1;
			}
			return checked(IndexOfElement1 + 1);
		}
	}

	static ByTypeDelayLoadedList()
	{
		if (typeof(TElement1) == typeof(TElement2))
		{
			throw new ShipAssertFailedException("Element types must be unique");
		}
	}

	public ByTypeDelayLoadedList()
	{
	}

	public ByTypeDelayLoadedList(TId elementId1, TId elementId2)
	{
		if (!EqualityComparer<TId>.Default.Equals(elementId1, default(TId)))
		{
			_element1 = elementId1;
		}
		if (!EqualityComparer<TId>.Default.Equals(elementId2, default(TId)))
		{
			_element2 = elementId2;
		}
	}

	public ByTypeDelayLoadedList(IEnumerable<TId> ids, ErrorValue error)
	{
		using IEnumerator<TId> enumerator = ids.GetEnumerator();
		if (enumerator.MoveNext())
		{
			if (EqualityComparer<TId>.Default.Equals(enumerator.Current, default(TId)))
			{
				throw new ErrorExceptionTag(33855305u, error, "Nil id");
			}
			_element1 = enumerator.Current;
		}
		if (enumerator.MoveNext())
		{
			if (EqualityComparer<TId>.Default.Equals(enumerator.Current, default(TId)))
			{
				throw new ErrorExceptionTag(33855306u, error, "Nil id");
			}
			_element2 = enumerator.Current;
		}
		if (enumerator.MoveNext())
		{
			throw new ErrorExceptionTag(33855307u, error, "Too many elements");
		}
	}

	public ByTypeDelayLoadedList(TElement1 element1, TElement2 element2)
	{
		_element1 = element1;
		_element2 = element2;
	}

	public IDelayLoadedListElementAccessor<TElementBase, TId> GetAccessor(int index)
	{
		if (index == IndexOfElement1)
		{
			return new ElementAccessorFromObject<TElementBase, TId>(_element1, delegate(TElementBase loadedElement)
			{
				SetLoaded(IndexOfElement1, loadedElement);
			});
		}
		if (index == IndexOfElement2)
		{
			return new ElementAccessorFromObject<TElementBase, TId>(_element2, delegate(TElementBase loadedElement)
			{
				SetLoaded(IndexOfElement2, loadedElement);
			});
		}
		throw new ArgumentOutOfRangeException();
	}

	public IEnumerable<IDelayLoadedListElementAccessor<TElementBase, TId>> GetAccessors()
	{
		if (_element1 != null)
		{
			yield return new ElementAccessorFromObject<TElementBase, TId>(_element1, delegate(TElementBase loadedElement)
			{
				SetLoaded(0, loadedElement);
			});
		}
		if (_element2 != null)
		{
			yield return new ElementAccessorFromObject<TElementBase, TId>(_element2, delegate(TElementBase loadedElement)
			{
				SetLoaded(1, loadedElement);
			});
		}
	}

	public int IndexOf(TId id)
	{
		if (_element1 != null)
		{
			if (_element1 is TId)
			{
				if (EqualityComparer<TId>.Default.Equals((TId)_element1, id))
				{
					return IndexOfElement1;
				}
			}
			else
			{
				EqualityComparer<TId> equalityComparer = EqualityComparer<TId>.Default;
				TElementBase val = (TElementBase)_element1;
				if (equalityComparer.Equals(val.Id, id))
				{
					return IndexOfElement1;
				}
			}
		}
		if (_element2 != null)
		{
			if (_element2 is TId)
			{
				if (EqualityComparer<TId>.Default.Equals((TId)_element2, id))
				{
					return IndexOfElement2;
				}
			}
			else
			{
				EqualityComparer<TId> equalityComparer2 = EqualityComparer<TId>.Default;
				TElementBase val2 = (TElementBase)_element2;
				if (equalityComparer2.Equals(val2.Id, id))
				{
					return IndexOfElement2;
				}
			}
		}
		return -1;
	}

	public int IndexOf(TElementBase element)
	{
		if (object.ReferenceEquals(_element1, element))
		{
			return IndexOfElement1;
		}
		if (object.ReferenceEquals(_element2, element))
		{
			return IndexOfElement2;
		}
		return -1;
	}

	public TId GetElementId(int index)
	{
		if (index == IndexOfElement1)
		{
			if (_element1 is TId)
			{
				return (TId)_element1;
			}
			TElementBase val = (TElementBase)_element1;
			return val.Id;
		}
		if (index == IndexOfElement2)
		{
			if (_element2 is TId)
			{
				return (TId)_element2;
			}
			TElementBase val2 = (TElementBase)_element2;
			return val2.Id;
		}
		throw new ArgumentOutOfRangeException();
	}

	public TElementBase GetLoadedElement(int index)
	{
		if (index == IndexOfElement1)
		{
			if (!(_element1 is TElementBase result))
			{
				throw new InvalidOperationException("Element is not loaded");
			}
			return result;
		}
		if (index == IndexOfElement2)
		{
			if (!(_element2 is TElementBase result2))
			{
				throw new InvalidOperationException("Element is not loaded");
			}
			return result2;
		}
		throw new ArgumentOutOfRangeException();
	}

	public bool IsLoaded(int index)
	{
		if (index == IndexOfElement1)
		{
			return _element1 is TElementBase;
		}
		if (index == IndexOfElement2)
		{
			return _element2 is TElementBase;
		}
		throw new ArgumentOutOfRangeException();
	}

	public void SetLoaded(int index, TElementBase element)
	{
		if (index == IndexOfElement1)
		{
			if (_element1 is TElementBase)
			{
				throw new InvalidOperationException("Element is already loaded");
			}
			if (!EqualityComparer<TId>.Default.Equals(element.Id, (TId)_element1))
			{
				throw new InvalidOperationException("Invalid element id for this index");
			}
			_element1 = element;
			return;
		}
		if (index == IndexOfElement2)
		{
			if (_element2 is TElementBase)
			{
				throw new InvalidOperationException("Element is already loaded");
			}
			if (!EqualityComparer<TId>.Default.Equals(element.Id, (TId)_element2))
			{
				throw new InvalidOperationException("Invalid element id for this index");
			}
			_element2 = element;
			return;
		}
		throw new ArgumentOutOfRangeException();
	}

	public void SetElement(int index, TElementBase element)
	{
		if (index == IndexOfElement1)
		{
			_element1 = element;
		}
		else if (index == IndexOfElement2)
		{
			_element2 = element;
		}
		throw new ArgumentOutOfRangeException();
	}

	public void Add(TElementBase element)
	{
		if (Count == 0)
		{
			_element1 = element;
			return;
		}
		if (Count == 1)
		{
			_element2 = element;
			return;
		}
		throw new InvalidOperationException();
	}

	public void Add(TId id)
	{
		if (Count == 0)
		{
			_element1 = id;
			return;
		}
		if (Count == 1)
		{
			_element2 = id;
			return;
		}
		throw new InvalidOperationException();
	}

	public void Insert(int index, TElementBase element)
	{
		throw new NotSupportedException();
	}

	public void Insert(int index, TId id)
	{
		throw new NotSupportedException();
	}

	public void RemoveAt(int index)
	{
		throw new NotSupportedException();
	}

	public void RemoveRange(int index, int count)
	{
		throw new NotSupportedException();
	}

	public IDelayLoadedList<TElementBase, TId> Clone()
	{
		throw new NotImplementedException();
	}

	public bool IsElementPresent<TElementType>() where TElementType : TElementBase
	{
		if (typeof(TElementType) == typeof(TElement1))
		{
			return _element1 != null;
		}
		if (typeof(TElementType) == typeof(TElement2))
		{
			return _element2 != null;
		}
		throw new ArgumentOutOfRangeException();
	}

	public TId GetElementId<TElementType>() where TElementType : TElementBase
	{
		if (typeof(TElementType) == typeof(TElement1))
		{
			if (_element1 is TId)
			{
				return (TId)_element1;
			}
			TElementBase val = (TElementBase)_element1;
			return val.Id;
		}
		if (typeof(TElementType) == typeof(TElement2))
		{
			if (_element2 is TId)
			{
				return (TId)_element2;
			}
			TElementBase val2 = (TElementBase)_element2;
			return val2.Id;
		}
		throw new ArgumentOutOfRangeException();
	}

	public TElementBase GetLoadedElement<TElementType>() where TElementType : TElementBase
	{
		if (typeof(TElementType) == typeof(TElement1))
		{
			if (!(_element1 is TElementBase result))
			{
				throw new InvalidOperationException("Element is not loaded");
			}
			return result;
		}
		if (typeof(TElementType) == typeof(TElement2))
		{
			if (!(_element2 is TElementBase result2))
			{
				throw new InvalidOperationException("Element is not loaded");
			}
			return result2;
		}
		throw new ArgumentOutOfRangeException();
	}

	public bool IsLoaded<TElementType>() where TElementType : TElementBase
	{
		if (typeof(TElementType) == typeof(TElement1))
		{
			return _element1 is TElementBase;
		}
		if (typeof(TElementType) == typeof(TElement2))
		{
			return _element2 is TElementBase;
		}
		throw new ArgumentOutOfRangeException();
	}

	public void SetLoaded<TElementType>(TElementType element) where TElementType : TElementBase
	{
		if (typeof(TElementType) == typeof(TElement1))
		{
			if (_element1 is TElementBase)
			{
				throw new InvalidOperationException("Element is already loaded");
			}
			_element1 = element;
			return;
		}
		if (typeof(TElementType) == typeof(TElement2))
		{
			if (_element2 is TElementBase)
			{
				throw new InvalidOperationException("Element is already loaded");
			}
			_element2 = element;
			return;
		}
		throw new ArgumentOutOfRangeException();
	}

	public void Set<TElementType>(TElementType element) where TElementType : TElementBase
	{
		if (typeof(TElementType) == typeof(TElement1))
		{
			_element1 = element;
			return;
		}
		if (typeof(TElementType) == typeof(TElement2))
		{
			_element2 = element;
			return;
		}
		throw new ArgumentOutOfRangeException();
	}

	public bool Remove<TElementType>() where TElementType : TElementBase
	{
		if (typeof(TElementType) == typeof(TElement1))
		{
			bool result = _element1 != null;
			_element1 = null;
			return result;
		}
		if (typeof(TElementType) == typeof(TElement2))
		{
			bool result2 = _element2 != null;
			_element2 = null;
			return result2;
		}
		throw new ArgumentOutOfRangeException();
	}
}
