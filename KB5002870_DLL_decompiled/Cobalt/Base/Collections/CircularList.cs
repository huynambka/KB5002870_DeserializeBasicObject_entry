using System;
using System.Collections.Generic;

namespace Cobalt.Base.Collections;

public class CircularList<T> : ListBase<T>
{
	private readonly int _maxLength;

	private readonly List<T> _list;

	private int _nextInsertIndex;

	public override int Count => _list.Count;

	public override bool IsReadOnly => false;

	public override T this[int index]
	{
		get
		{
			return _list[TranslateIndex(index)];
		}
		set
		{
			_list[TranslateIndex(index)] = value;
		}
	}

	public CircularList(int maxLength)
	{
		if (maxLength <= 0)
		{
			throw new ArgumentOutOfRangeException("maxLength");
		}
		_maxLength = maxLength;
		_list = new List<T>(maxLength);
	}

	public override void Add(T item)
	{
		if (_nextInsertIndex >= _maxLength)
		{
			_nextInsertIndex = 0;
		}
		if (_nextInsertIndex >= _list.Count)
		{
			_list.Add(item);
		}
		else
		{
			_list[_nextInsertIndex] = item;
		}
		checked
		{
			_nextInsertIndex++;
		}
	}

	public override void Clear()
	{
		_list.Clear();
		_nextInsertIndex = 0;
	}

	public override bool Contains(T item)
	{
		return _list.Contains(item);
	}

	public override bool Remove(T item)
	{
		throw new NotImplementedException();
	}

	public override IEnumerator<T> GetEnumerator()
	{
		checked
		{
			for (int i = _nextInsertIndex; i < _list.Count; i++)
			{
				yield return _list[i];
			}
			for (int j = 0; j < _nextInsertIndex; j++)
			{
				yield return _list[j];
			}
		}
	}

	public override int IndexOf(T item)
	{
		return TranslateFromListToClientIndex(_list.IndexOf(item));
	}

	public override void Insert(int index, T item)
	{
		throw new NotSupportedException();
	}

	public override void RemoveAt(int index)
	{
		throw new NotSupportedException();
	}

	private int TranslateIndex(int i)
	{
		throw new NotImplementedException();
	}

	private int TranslateFromListToClientIndex(int i)
	{
		throw new NotImplementedException();
	}
}
