using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace AbsBlobStore;

public class IdNamespace : ICollection<Tuple<Type, int>>, IEnumerable<Tuple<Type, int>>, IEnumerable
{
	private readonly Dictionary<Type, int> _elementTypeToId = new Dictionary<Type, int>();

	private readonly Dictionary<int, Type> _idToElementType = new Dictionary<int, Type>();

	public int Count => _elementTypeToId.Count;

	public bool IsReadOnly => true;

	public int GetElementId(Type element)
	{
		if (!_elementTypeToId.TryGetValue(element, out var value))
		{
			throw new ErrorException(new Error(ErrorCodes.InvalidSerialization, "Unknown element type"));
		}
		return value;
	}

	public Type GetElementType(int id, bool nullIfNotFound = false)
	{
		if (!_idToElementType.TryGetValue(id, out var value))
		{
			if (!nullIfNotFound)
			{
				throw new ErrorException(new Error(ErrorCodes.InvalidSerialization, "Unknown element id"));
			}
			return null;
		}
		return value;
	}

	public void Add(Type type, int id, bool idToTypeOnly)
	{
		if (!idToTypeOnly)
		{
			_elementTypeToId.Add(type, id);
		}
		_idToElementType.Add(id, type);
	}

	public void Add(Tuple<Type, int> item, bool idToTypeOnly)
	{
		if (!idToTypeOnly)
		{
			_elementTypeToId.Add(item.Item1, item.Item2);
		}
		_idToElementType.Add(item.Item2, item.Item1);
	}

	public IEnumerator<Tuple<Type, int>> GetEnumerator()
	{
		return _elementTypeToId.Select((KeyValuePair<Type, int> pair) => new Tuple<Type, int>(pair.Key, pair.Value)).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _elementTypeToId.GetEnumerator();
	}

	public void Add(Type type, int id)
	{
		_elementTypeToId.Add(type, id);
		_idToElementType.Add(id, type);
	}

	public void Add(Tuple<Type, int> item)
	{
		_elementTypeToId.Add(item.Item1, item.Item2);
		_idToElementType.Add(item.Item2, item.Item1);
	}

	public void Clear()
	{
		throw new NotSupportedException();
	}

	public bool Contains(Tuple<Type, int> item)
	{
		throw new NotSupportedException();
	}

	public void CopyTo(Tuple<Type, int>[] array, int arrayIndex)
	{
		throw new NotSupportedException();
	}

	public bool Remove(Tuple<Type, int> item)
	{
		throw new NotSupportedException();
	}
}
